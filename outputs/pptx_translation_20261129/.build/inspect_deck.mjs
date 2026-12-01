import fs from 'node:fs/promises';
import path from 'node:path';
import { pathToFileURL } from 'node:url';

// 新增：读取原稿并在 E 盘保存工作副本和排版预览。
const workspace = 'E:/UnityTest/CAT204_TC_Group/outputs/pptx_translation_20261129';
const build = path.join(workspace, '.build');
const modulePath = 'C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt/dependencies/node/node_modules/@oai/artifact-tool/dist/artifact_tool.mjs';
const { FileBlob, PresentationFile } = await import(pathToFileURL(modulePath).href);
await fs.mkdir(build, { recursive: true });
await fs.copyFile('D:/Google Save/W1 - S1 - What Makes You Feel There (4).pptx', path.join(build, 'source.pptx'));
const presentation = await PresentationFile.importPptx(await FileBlob.load(path.join(build, 'source.pptx')));
const inspection = await presentation.inspect({ select: '$.slides[*]', include: ['id', 'index', 'layout', 'elements.id', 'elements.kind', 'elements.text', 'elements.position', 'elements.paragraphs'] });
await fs.writeFile(path.join(build, 'source-inspection.ndjson'), inspection.ndjson);
console.log(`Imported ${presentation.slides.items.length} slides`);
const montage = await presentation.export({ format: 'png', montage: true, scale: 0.5 });
await fs.writeFile(path.join(build, 'source-montage.png'), new Uint8Array(await montage.arrayBuffer()));
console.log('Saved original montage');
