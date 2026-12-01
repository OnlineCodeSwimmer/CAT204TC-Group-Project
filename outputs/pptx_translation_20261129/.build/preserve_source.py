import copy
import json
import zipfile
from pathlib import Path
from lxml import etree

BUILD = Path(r'E:\UnityTest\CAT204_TC_Group\outputs\pptx_translation_20261129\.build')
NS = {'a': 'http://schemas.openxmlformats.org/drawingml/2006/main', 'p': 'http://schemas.openxmlformats.org/presentationml/2006/main'}
translations = json.loads((BUILD / 'translations.json').read_text(encoding='utf-8'))
translated_parts = {}

# 修改：只替换原始文字节点，保留原稿的母版、列表样式和图片关系。
with zipfile.ZipFile(BUILD / 'source.pptx') as source, zipfile.ZipFile(BUILD / 'candidate.pptx') as authored:
    for slide_number, slide_translation in enumerate(translations, 1):
        part_name = f'ppt/slides/slide{slide_number}.xml'
        root = etree.fromstring(source.read(part_name))
        authored_root = etree.fromstring(authored.read(part_name))
        source_shapes = root.findall('.//p:sp', NS)
        for shape, shape_translation in zip(source_shapes, slide_translation, strict=True):
            paragraphs = []
            for paragraph in shape.findall('.//a:p', NS):
                if paragraph.findall('.//a:t', NS):
                    paragraphs.append(paragraph)
            for paragraph, paragraph_translation in zip(paragraphs, shape_translation, strict=True):
                for text_node, replacement in zip(paragraph.findall('.//a:t', NS), paragraph_translation, strict=True):
                    parts = replacement.split('\n')
                    text_node.text = parts[0]
                    run = text_node.getparent()
                    properties = run.find('a:rPr', NS)
                    if properties is not None:
                        properties.set('lang', 'zh-CN')
                        properties.set('altLang', 'en-US')
                    for part in parts[1:]:
                        next_run = copy.deepcopy(run)
                        next_run.find('a:t', NS).text = part
                        run.addnext(etree.Element(f'{{{NS["a"]}}}br'))
                        run.getnext().addnext(next_run)
                        run = next_run

        # 新增：复用演示文稿工具生成的中文页眉及示意图标签。
        tree = root.find('p:cSld/p:spTree', NS)
        maximum_id = max(int(node.get('id')) for node in tree.findall('.//p:cNvPr', NS))
        label_names = {'中文课程页眉', '按钮：按下', '开关：拨动', '旋钮：旋转', '灯光反馈'}
        for shape in authored_root.findall('.//p:sp', NS):
            identifier = shape.find('p:nvSpPr/p:cNvPr', NS)
            if identifier.get('name') not in label_names:
                continue
            overlay = copy.deepcopy(shape)
            maximum_id += 1
            overlay.find('p:nvSpPr/p:cNvPr', NS).set('id', str(maximum_id))
            tree.append(overlay)
        translated_parts[part_name] = etree.tostring(root, encoding='UTF-8', xml_declaration=True, standalone=True)

    with zipfile.ZipFile(BUILD / 'candidate-preserved.pptx', 'w', compression=zipfile.ZIP_DEFLATED) as output:
        for entry in source.infolist():
            data = translated_parts.get(entry.filename)
            if data is None:
                data = source.read(entry.filename)
            output.writestr(entry, data)
print(json.dumps({'translated_slides': len(translated_parts), 'preserved_other_parts': True}))
