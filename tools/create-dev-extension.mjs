import { cpSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { basename, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const SourceDirectory = fileURLToPath(new URL('../vscode', import.meta.url));
const DevDirectory = fileURLToPath(new URL('../artifacts/vscode-dev', import.meta.url));
const ExcludedNames = ['node_modules', 'test'];

function createDevManifest(manifestText) {
    const { name } = JSON.parse(manifestText);
    const devName = `${name}-dev`;
    const manifest = JSON.parse(manifestText.replaceAll(`${name}.`, `${devName}.`));
    const { customEditors } = manifest.contributes;
    const editorAssociations = Object.fromEntries(
        customEditors.flatMap(({ viewType, selector }) => selector.map(({ filenamePattern }) => [filenamePattern, viewType])),
    );

    manifest.name = devName;
    manifest.version += '-dev';
    manifest.displayName += ' (Dev)';
    manifest.contributes.configurationDefaults = {
        'workbench.editorAssociations': editorAssociations,
        'workbench.diffEditorAssociations': editorAssociations,
    };

    return manifest;
}

rmSync(DevDirectory, { recursive: true, force: true });
cpSync(SourceDirectory, DevDirectory, {
    recursive: true,
    filter: path => !ExcludedNames.includes(basename(path)) && !path.endsWith('.vsix'),
});

const manifest = createDevManifest(readFileSync(join(SourceDirectory, 'package.json'), 'utf8'));
writeFileSync(join(DevDirectory, 'package.json'), `${JSON.stringify(manifest, null, 2)}\n`);
