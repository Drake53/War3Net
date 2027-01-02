const vscode = require('vscode');

const ReloadDelayMilliseconds = 200;

class ImagePreviewProvider {
    constructor(extensionUri, imageDecoder) {
        this._mediaUri = vscode.Uri.joinPath(extensionUri, 'media');
        this._imageDecoder = imageDecoder;
        this._webviewPanels = new Map();
        this._lastPreviewId = 0;
    }

    copyImage(previewId) {
        const webviewPanel = this._webviewPanels.get(previewId);
        webviewPanel.reveal();
        webviewPanel.webview.postMessage({ type: 'copyImage' });
    }

    saveImage(previewId) {
        this._webviewPanels.get(previewId).webview.postMessage({ type: 'saveImage' });
    }

    openCustomDocument(uri) {
        return { uri, dispose() {} };
    }

    resolveCustomEditor(document, webviewPanel) {
        const { webview } = webviewPanel;
        const { uri } = document;
        const extension = uri.path.slice(uri.path.lastIndexOf('.'));
        const previewId = ++this._lastPreviewId;
        this._webviewPanels.set(previewId, webviewPanel);

        const readFile = async () => {
            try {
                return { fileBytes: new Uint8Array(await vscode.workspace.fs.readFile(uri)) };
            } catch (error) {
                return { errorMessage: error.message };
            }
        };

        let filePromise = readFile();

        let abortController = new AbortController();

        const sendImage = async ({ fileId, preferredLevel }) => {
            abortController.abort();
            abortController = new AbortController();

            const { signal } = abortController;
            const { fileBytes, errorMessage } = await filePromise;
            if (signal.aborted) {
                return;
            }

            if (errorMessage) {
                webview.postMessage({ fileId, type: 'error', errorMessage });
            } else {
                this._imageDecoder.decode({ extension, fileBytes, preferredLevel }, message => webview.postMessage({ fileId, ...message }), signal);
            }
        };

        const savePng = async pngBytes => {
            const isReadOnly = vscode.workspace.fs.isWritableFileSystem(uri.scheme) === false;
            const authority = uri.scheme === 'git' ? uri.authority : '';
            const baseUri = isReadOnly ? vscode.Uri.from({ scheme: 'file', authority, path: uri.path }) : uri;
            const targetUri = await vscode.window.showSaveDialog({
                defaultUri: baseUri.with({ path: `${uri.path.slice(0, -extension.length)}.png` }),
                filters: { 'PNG Image': ['png'] },
            });
            if (!targetUri) {
                return;
            }

            try {
                await vscode.workspace.fs.writeFile(targetUri, pngBytes);
            } catch (error) {
                vscode.window.showErrorMessage(`Unable to save the image: ${error.message}`);
            }
        };

        const handleMessage = message => {
            switch (message.type) {
                case 'requestImage':
                    sendImage(message);
                    break;
                case 'saveImage':
                    savePng(message.pngBytes);
                    break;
                case 'copyFailed':
                    vscode.window.showErrorMessage(`Unable to copy the image: ${message.errorMessage}`);
                    break;
            }
        };

        const reload = () => {
            filePromise = readFile();
            webview.postMessage({ type: 'fileChanged' });
        };

        let reloadTimer;

        const reloadWhenChanged = changedUri => {
            if (changedUri.toString() === uri.toString()) {
                clearTimeout(reloadTimer);
                reloadTimer = setTimeout(reload, ReloadDelayMilliseconds);
            }
        };

        const directoryUri = vscode.Uri.joinPath(uri, '..');
        const watcher = vscode.workspace.createFileSystemWatcher(new vscode.RelativePattern(directoryUri, '*'));
        watcher.onDidChange(reloadWhenChanged);
        watcher.onDidCreate(reloadWhenChanged);
        webviewPanel.onDidDispose(() => {
            this._webviewPanels.delete(previewId);
            abortController.abort();
            clearTimeout(reloadTimer);
            watcher.dispose();
        });

        webview.options = {
            enableScripts: true,
            localResourceRoots: [this._mediaUri],
        };
        webview.onDidReceiveMessage(handleMessage);
        webview.html = this._getHtml(webview, previewId);
    }

    _getHtml(webview, previewId) {
        const bodyContext = JSON.stringify({ preventDefaultContextMenuItems: true });
        const imageContext = JSON.stringify({ webviewSection: 'image', previewId });
        const scriptUri = webview.asWebviewUri(vscode.Uri.joinPath(this._mediaUri, 'imagePreview.js'));
        const styleUri = webview.asWebviewUri(vscode.Uri.joinPath(this._mediaUri, 'imagePreview.css'));
        const contentSecurityPolicy = [
            `default-src 'none'`,
            `script-src ${webview.cspSource}`,
            `style-src ${webview.cspSource}`,
        ].join('; ');

        return `<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta http-equiv="Content-Security-Policy" content="${contentSecurityPolicy}">
    <link rel="stylesheet" href="${styleUri}">
    <title>BLP Viewer</title>
</head>
<body data-vscode-context='${bodyContext}'>
    <div id="toolbar" hidden>
        <div id="level">
            <span id="level-label">Mipmap</span>
            <div id="level-dropdown">
                <button id="level-button" aria-haspopup="listbox" aria-expanded="false" aria-labelledby="level-label level-button"></button>
                <ul id="level-list" role="listbox" aria-labelledby="level-label" hidden></ul>
            </div>
        </div>
        <label><input id="alpha" type="checkbox"> Alpha</label>
        <button id="zoom-out" title="Zoom out">−</button>
        <span id="zoom"></span>
        <button id="zoom-in" title="Zoom in">+</button>
        <button id="zoom-fit">Fit</button>
        <span id="details"></span>
    </div>
    <div id="error" role="alert" hidden></div>
    <div id="viewport" tabindex="0" data-vscode-context='${imageContext}' hidden><canvas id="canvas"></canvas></div>
    <script type="module" src="${scriptUri}"></script>
</body>
</html>`;
    }
}

async function activate(context) {
    const { ImageDecoder } = await import(vscode.Uri.joinPath(context.extensionUri, 'src', 'imageDecoder.js').toString());
    const imageDecoder = new ImageDecoder(
        vscode.Uri.joinPath(context.extensionUri, 'src', 'decoderHost.js'),
        vscode.Uri.joinPath(context.extensionUri, 'wasm', 'wwwroot', '_framework'),
    );

    const imagePreviewProvider = new ImagePreviewProvider(context.extensionUri, imageDecoder);
    const viewType = `${context.extension.packageJSON.name}.blpViewer`;

    context.subscriptions.push(
        imageDecoder,
        vscode.commands.registerCommand(`${viewType}.copyImage`, ({ previewId }) => imagePreviewProvider.copyImage(previewId)),
        vscode.commands.registerCommand(`${viewType}.saveImageAs`, ({ previewId }) => imagePreviewProvider.saveImage(previewId)),
        vscode.window.registerCustomEditorProvider(
            viewType,
            imagePreviewProvider,
            {
                supportsMultipleEditorsPerDocument: true,
                webviewOptions: { retainContextWhenHidden: true },
            },
        ),
    );
}

module.exports = { activate };
