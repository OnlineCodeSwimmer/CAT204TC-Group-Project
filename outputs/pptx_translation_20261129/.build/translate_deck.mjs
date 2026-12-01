import fs from 'node:fs/promises';
import path from 'node:path';
import { pathToFileURL } from 'node:url';

const workspace = 'E:/UnityTest/CAT204_TC_Group/outputs/pptx_translation_20261129';
const build = path.join(workspace, '.build');
const modulePath = 'C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt/dependencies/node/node_modules/@oai/artifact-tool/dist/artifact_tool.mjs';
const { FileBlob, PresentationFile } = await import(pathToFileURL(modulePath).href);
const translations = JSON.parse(await fs.readFile(path.join(build, 'translations.json'), 'utf8'));
const presentation = await PresentationFile.importPptx(await FileBlob.load(path.join(build, 'source.pptx')));
const inspection = await presentation.inspect({ select: '$.slides[*]', include: ['id', 'index', 'elements.id', 'elements.kind', 'elements.text', 'elements.position', 'elements.paragraphs'] });

// 修改：从后向前替换每个文字片段，保留原段落、字号和局部强调格式。
for (const record of inspection.records) {
    let textIndex = 0;
    for (const element of record.elements) {
        if (element.kind !== 'textbox') continue;
        const replacement = translations[record.index][textIndex];
        const shape = presentation.resolve(element.id);
        const edits = [];
        let offset = 0;
        for (let paragraphIndex = 0; paragraphIndex < element.paragraphs.length; paragraphIndex++) {
            const paragraph = element.paragraphs[paragraphIndex];
            const targetRuns = replacement[paragraphIndex];
            if (paragraph.runs.length !== targetRuns.length) throw new Error(`Run count differs on slide ${record.index + 1}`);
            for (let runIndex = 0; runIndex < paragraph.runs.length; runIndex++) {
                const run = paragraph.runs[runIndex];
                edits.push({ offset, length: run.text.length, text: targetRuns[runIndex] });
                offset += run.text.length;
            }
            offset++;
        }
        for (let editIndex = edits.length - 1; editIndex >= 0; editIndex--) {
            const edit = edits[editIndex];
            shape.text.getRange(edit.offset, edit.length).text = edit.text;
        }
        textIndex++;
    }
}

// 新增：翻译页眉中的课程名称，保留校徽和课程编号。
for (const slide of presentation.slides.items) {
    const heading = slide.shapes.add({ geometry: 'textbox', name: '中文课程页眉', position: { left: 116, top: 26, width: 520, height: 40 }, fill: '#FFFFFF', line: { fill: 'none', width: 0 } });
    heading.text = '沉浸感与虚拟世界';
    heading.text.style = { typeface: '等线', fontSize: '21pt', bold: true, color: '#050642', alignment: 'left', verticalAlignment: 'middle', insets: 0 };
}

// 新增：为示意图的四个英文标签覆盖可编辑的中文标签，原图保持完整。
const diagramSlide = presentation.slides.items[11];
const diagramLabels = [
    { text: '按钮：按下', x: 55, y: 162, width: 130, height: 28 },
    { text: '开关：拨动', x: 218, y: 162, width: 120, height: 28 },
    { text: '旋钮：旋转', x: 376, y: 162, width: 135, height: 28 },
    { text: '灯光反馈', x: 219, y: 283, width: 86, height: 43 }
];
const picture = { left: 321.29, top: 223.17, width: 637.41, height: 425.33 };
for (const label of diagramLabels) {
    const shape = diagramSlide.shapes.add({ geometry: 'textbox', name: label.text, position: { left: picture.left + label.x * picture.width / 544, top: picture.top + label.y * picture.height / 363, width: label.width * picture.width / 544, height: label.height * picture.height / 363 }, fill: '#FFFFFF', line: { fill: 'none', width: 0 } });
    shape.text = label.text;
    shape.text.style = { typeface: '等线', fontSize: '17pt', bold: true, color: '#000000', alignment: 'center', verticalAlignment: 'middle', insets: 0 };
}

await fs.mkdir(path.join(build, 'previews'), { recursive: true });
await (await PresentationFile.exportPptx(presentation)).save(path.join(build, 'candidate.pptx'));
const after = await presentation.inspect({ select: '$.slides[*]', include: ['id', 'index', 'elements.id', 'elements.kind', 'elements.text', 'elements.position', 'elements.paragraphs'] });
await fs.writeFile(path.join(build, 'translated-inspection.ndjson'), after.ndjson);
for (let index = 0; index < presentation.slides.items.length; index++) {
    const slide = presentation.slides.items[index];
    const image = await presentation.export({ slide, format: 'png', scale: 1 });
    await fs.writeFile(path.join(build, 'previews', `slide-${String(index + 1).padStart(2, '0')}.png`), new Uint8Array(await image.arrayBuffer()));
    console.log(`Rendered translated slide ${index + 1}`);
}
const montage = await presentation.export({ format: 'png', montage: true, scale: 0.5 });
await fs.writeFile(path.join(build, 'translated-montage.png'), new Uint8Array(await montage.arrayBuffer()));
console.log('Translated candidate saved');
