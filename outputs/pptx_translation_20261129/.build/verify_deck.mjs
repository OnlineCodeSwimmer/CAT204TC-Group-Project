import fs from 'node:fs/promises';
import path from 'node:path';
import { pathToFileURL } from 'node:url';

// 新增：重新读取最终 PPTX，核对全部译文并检查保存后的渲染结果。
const workspace = 'E:/UnityTest/CAT204_TC_Group/outputs/pptx_translation_20261129';
const build = path.join(workspace, '.build');
const modulePath = 'C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt/dependencies/node/node_modules/@oai/artifact-tool/dist/artifact_tool.mjs';
const { FileBlob, PresentationFile } = await import(pathToFileURL(modulePath).href);
const presentation = await PresentationFile.importPptx(await FileBlob.load(path.join(workspace, 'output', 'translated-zh.pptx')));
const translations = JSON.parse(await fs.readFile(path.join(build, 'translations.json'), 'utf8'));
const inspection = await presentation.inspect({ select: '$.slides[*]', include: ['index', 'elements.kind', 'elements.text'] });
await fs.mkdir(path.join(build, 'final-previews'), { recursive: true });
const changedPreviews = [];
for (const record of inspection.records) {
    let textIndex = 0;
    for (const element of record.elements) {
        if (element.kind !== 'textbox' || textIndex >= translations[record.index].length) continue;
        const expectedParagraphs = [];
        for (const paragraph of translations[record.index][textIndex]) expectedParagraphs.push(paragraph.join(''));
        if (element.text.trimEnd() !== expectedParagraphs.join('\n')) throw new Error(`Text differs on slide ${record.index + 1}`);
        textIndex++;
    }
    if (textIndex !== translations[record.index].length) throw new Error(`Text missing on slide ${record.index + 1}`);
    const filename = `slide-${String(record.index + 1).padStart(2, '0')}.png`;
    const rendered = await presentation.export({ slide: presentation.slides.items[record.index], format: 'png', scale: 1 });
    const bytes = Buffer.from(await rendered.arrayBuffer());
    await fs.writeFile(path.join(build, 'final-previews', filename), bytes);
    if (!bytes.equals(await fs.readFile(path.join(build, 'previews', filename)))) changedPreviews.push(record.index + 1);
}
console.log(JSON.stringify({ verifiedSlides: inspection.records.length, changedPreviews }));
