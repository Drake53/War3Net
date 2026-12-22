const IsNode = typeof process === 'object' && typeof process.versions?.node === 'string';

function startProcess(scriptUri, onMessage, onStop) {
    const { fork } = process.getBuiltinModule('node:child_process');
    const child = fork(new URL(scriptUri.toString()), {
        env: { ...process.env, ELECTRON_RUN_AS_NODE: '1' },
        execArgv: [],
        serialization: 'advanced',
        stdio: ['ignore', 'ignore', 'ignore', 'ipc'],
    });
    child.on('message', onMessage);
    child.on('error', onStop);
    child.on('exit', onStop);

    return {
        post: message => child.send(message),
        stop: () => child.kill(),
    };
}

function startWebWorker(scriptUri, onMessage, onStop) {
    const worker = new Worker(scriptUri.toString());
    worker.onmessage = ({ data }) => onMessage(data);
    worker.onerror = onStop;

    return {
        post: message => worker.postMessage(message),
        stop: () => {
            worker.terminate();
            onStop();
        },
    };
}

export class ImageDecoder {
    constructor(scriptUri, frameworkUri) {
        this._scriptUri = scriptUri;
        this._frameworkUri = frameworkUri;
        this._host = null;
        this._lastRequestId = 0;
        this._pendingRequests = new Map();
        this._isIsolatingRequests = false;
    }

    decode(request, onMessage, abortSignal) {
        const requestId = ++this._lastRequestId;
        const pendingRequest = { request, onMessage, isPosted: false };
        this._pendingRequests.set(requestId, pendingRequest);
        this._postPendingRequests();

        abortSignal.addEventListener('abort', () => {
            if (!this._pendingRequests.delete(requestId)) {
                return;
            }

            if (pendingRequest.isPosted) {
                this._host.post({ cancelledRequestId: requestId });
            }

            this._postPendingRequests();
        });
    }

    dispose() {
        this._pendingRequests.clear();
        this._host?.stop();
    }

    _postPendingRequests() {
        if (this._pendingRequests.size === 0) {
            this._isIsolatingRequests = false;
            return;
        }

        this._host ??= this._startHost();

        const pendingRequests = [...this._pendingRequests];
        for (const [requestId, pendingRequest] of this._isIsolatingRequests ? pendingRequests.slice(0, 1) : pendingRequests) {
            if (!pendingRequest.isPosted) {
                pendingRequest.isPosted = true;
                this._host.post({ requestId, ...pendingRequest.request });
            }
        }
    }

    _replaceHost() {
        const stoppedHost = this._host;
        this._host = null;
        stoppedHost.stop();

        for (const pendingRequest of this._pendingRequests.values()) {
            pendingRequest.isPosted = false;
        }

        this._postPendingRequests();
    }

    _startHost() {
        const handleMessage = ({ requestId, message, isFatal }) => {
            if (this._host !== host) {
                return;
            }

            const pendingRequest = this._pendingRequests.get(requestId);
            if (message.type === 'done' || message.type === 'error') {
                this._pendingRequests.delete(requestId);
            }

            pendingRequest?.onMessage(message);

            if (isFatal) {
                this._replaceHost();
            } else {
                this._postPendingRequests();
            }
        };

        const handleStop = () => {
            if (this._host !== host) {
                return;
            }

            const postedRequests = [...this._pendingRequests].filter(([, { isPosted }]) => isPosted);
            if (postedRequests.length === 1) {
                const [[requestId, { onMessage }]] = postedRequests;
                this._pendingRequests.delete(requestId);
                onMessage({ type: 'error', errorMessage: 'The image decoder stopped unexpectedly.' });
            } else {
                this._isIsolatingRequests = true;
            }

            this._replaceHost();
        };

        const host = (IsNode ? startProcess : startWebWorker)(this._scriptUri, handleMessage, handleStop);
        host.post({ frameworkUrl: this._frameworkUri.toString() });

        return host;
    }
}
