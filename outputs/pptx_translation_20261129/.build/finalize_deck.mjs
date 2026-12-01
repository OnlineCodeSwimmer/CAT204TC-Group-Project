import fs from 'node:fs/promises';
import path from 'node:path';
import { createHash } from 'node:crypto';
import { pathToFileURL } from 'node:url';

// 新增：验证页数、原稿字体、页面尺寸和 PPTX 结构后生成交付文件。
const workspace = 'E:/UnityTest/CAT204_TC_Group/outputs/pptx_translation_20261129';
const build = path.join(workspace, '.build');
const skill = 'C:/Users/望兴腾/.codex/plugins/cache/openai-primary-runtime/presentations/26.1123.11515/skills/presentations';
const python = 'C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt/dependencies/python/python.exe';
process.env.RUNTIME_NODE_MODULES = 'C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt/dependencies/node/node_modules';
const { finalizePresentation } = await import(pathToFileURL(path.join(skill, 'container_tools/artifact_tool_utils.mjs')).href);
const source = path.join(build, 'source.pptx');
await fs.mkdir(path.join(workspace, 'output'), { recursive: true });
const result = await finalizePresentation({
    workspaceDir: workspace,
    candidatePath: path.join(build, 'candidate-preserved.pptx'),
    finalPath: path.join(workspace, 'output', 'translated-zh.pptx'),
    pythonExecutable: python,
    integrityValidatorPath: path.join(skill, 'container_tools/inspect_presentation_package_integrity.py'),
    layoutValidatorPath: path.join(skill, 'container_tools/inspect_presentation_layout_geometry.py'),
    explicitTotalSlideCount: 17,
    requiredNativeTableOwnerSlides: [],
    requiredNativeChartOwnerSlides: [],
    layoutArgs: ['--expected-slide-size-emu', '12192000,6858000', '--validate-bullet-geometry', '--validate-heading-fit'],
    fontPolicy: { basis: 'reference', families: ['Noto Sans SC'], scriptFonts: { ea: '等线' }, referencePath: source, referenceSha256: createHash('sha256').update(await fs.readFile(source)).digest('hex') },
    verifyArtifactToolImport: true,
    receiptPath: path.join(build, 'validation-preserved.json')
});
console.log(JSON.stringify(result));
