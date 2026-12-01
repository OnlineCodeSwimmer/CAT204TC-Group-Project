import io
import json
import re
from pathlib import Path

import pdfplumber
from PIL import Image
from pypdf import PdfReader, PdfWriter
from pypdf.generic import ContentStream, NameObject, TextStringObject
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas

WORK = Path(__file__).parent
W, H = 960, 540
FONT, BOLD = 'YaHei', 'YaHeiBold'
NAVY = (0, 6 / 255, 67 / 255)
DARK = (0.15, 0.14, 0.13)
RED = (0.62, 0.20, 0.12)
pdfmetrics.registerFont(TTFont(FONT, 'C:/Windows/Fonts/msyh.ttc'))
pdfmetrics.registerFont(TTFont(BOLD, 'C:/Windows/Fonts/msyhbd.ttc'))
translations = json.loads((WORK / 'translation.json').read_text(encoding='utf-8'))

# 新增：按字体实际宽度折行，保留粗体，并避免标点落在行首或行尾。
def text_width(parts, size):
    return sum(pdfmetrics.stringWidth(value, font, size) for value, font in parts)


def wrap_text(value, size, width):
    tokens = []
    for index, span in enumerate(value.split('**')):
        font = BOLD if index % 2 else FONT
        for token in re.findall(r'[\x21-\x7e]+|\s+|[^\x00-\x7f]', span):
            tokens.append((token, font))
    lines = []
    row = []
    row_width = 0
    for token, font in tokens:
        if token.isspace() and not row:
            continue
        token_width = pdfmetrics.stringWidth(token, font, size)
        if row and row_width + token_width > width and not token.isspace():
            carried = []
            if token[0] in '，。！？：、；）》】」”％' or row[-1][0] in '（《【「“':
                carried.insert(0, row.pop())
            while row and row[-1][0].isspace():
                row.pop()
            if row:
                lines.append(row)
            row = carried
            row_width = text_width(row, size)
        if row or not token.isspace():
            row.append((token, font))
            row_width += token_width
    if row:
        lines.append(row)
    assert all(text_width(line, size) <= width + 0.5 for line in lines), value
    return lines


def draw_line(pdf, parts, x, y, size):
    text = pdf.beginText(x, H - y)
    buffer = ''
    prev_font = None
    for value, font in parts:
        if font != prev_font:
            if buffer:
                text.textOut(buffer)
            text.setFont(font, size)
            buffer = ''
            prev_font = font
        buffer += value
    if buffer:
        text.textOut(buffer)
    pdf.drawText(text)


def text_at(pdf, value, x, y, size, font=FONT, centered=False, color=(0, 0, 0)):
    pdf.setFillColorRGB(*color)
    pdf.setFont(font, size)
    if centered:
        pdf.drawCentredString(x, H - y, value)
    else:
        pdf.drawString(x, H - y, value)


# 新增：在原图上覆盖中文标签，保留插图、线条与配色。
FIGURE_LABELS = {
    10: [
        (97, 326, 43, 9, '真手（遮挡）', 5.5, DARK),
        (147, 335, 47, 8, '橡胶手（可见）', 5.5, DARK),
        (241, 286, 58, 10, '同步轻刷', 6.5, DARK),
        (229, 360, 25, 6, '真手', 5.1, DARK),
        (278, 360, 29, 6, '橡胶手', 5.1, DARK),
        (398, 353, 32, 9, '所有权感', 6.0, RED),
        (367, 373, 53, 12, '“这是我的手！”', 6.8, DARK),
    ],
    12: [
        (412, 217, 50, 13, '是什么', 10, DARK),
        (555, 217, 77, 13, '需要什么', 10, DARK),
        (266, 261, 49, 17, '大脑', 13, DARK),
        (263, 339, 52, 17, '事件', 13, DARK),
        (267, 417, 47, 17, '身体', 13, DARK),
        (387, 244, 62, 15, '临场感', 11, RED),
        (563, 244, 76, 15, '多感官', 11, RED),
        (387, 315, 62, 15, '错觉', 11, RED),
        (563, 315, 76, 15, '因果关系', 11, RED),
        (380, 386, 72, 15, '身体所有权', 11, RED),
        (563, 386, 76, 15, '感官信号对应', 11, RED),
    ],
}


def draw_figure_labels(pdf, number):
    if number not in FIGURE_LABELS:
        return
    ref = Image.open(WORK / f'ref-{number:02d}.png').convert('RGB')
    for x, y, width, height, label, size, color in FIGURE_LABELS[number]:
        sample = ref.getpixel((x + 1, y + 1))
        pdf.setFillColorRGB(*(channel / 255 for channel in sample))
        pdf.rect(x, H - y - height, width, height, fill=1, stroke=0)
        text_at(pdf, label, x + width / 2, y + height / 2 + size * 0.36, size, BOLD, True, color)


def draw_bullets(pdf, source_page, translated, number):
    bullet_specs = []
    for line in source_page.extract_text_lines(return_chars=True, x_tolerance=1.7):
        if line['top'] < 167 or line['text'].startswith('IMMERSION'):
            continue
        if line['text'].startswith('•'):
            start = line['x0']
            size = round(line['chars'][0]['size'])
            bullet_specs.append([start, size, line['top'], line['bottom']])
        elif bullet_specs:
            bullet_specs[-1][3] = line['bottom']
    assert len(bullet_specs) == len(translated), (number, bullet_specs, len(translated))
    for scale in (1.0, 0.95, 0.90, 0.85):
        position = bullet_specs[0][2]
        layouts = []
        for index, spec in enumerate(bullet_specs):
            x, source_size, top, bottom = spec
            size = source_size * scale
            if index:
                original_gap = top - bullet_specs[index - 1][3]
                position += min(max(original_gap, 8), 25)
            width = 894 - x - 18
            rows = wrap_text(translated[index], size, width)
            layouts.append((x, position, size, rows))
            position += len(rows) * size * 1.17
        if position < 500:
            break
    assert position < 500, (number, position)
    for x, top, size, rows in layouts:
        pdf.setFillColorRGB(0, 0, 0)
        pdf.circle(x + 3, H - top - size * 0.56, size * 0.088, stroke=0, fill=1)
        for index, row in enumerate(rows):
            draw_line(pdf, row, x + 18, top + size * (0.88 + index * 1.17), size)


# 修改：只移除原 PDF 的英文文字绘制，保留原页的图像及其他图形。
writer = PdfWriter(clone_from=WORK / 'source.pdf')
form = writer.root_object.get('/AcroForm')
if form is not None and not form.get_object().get('/Fields'):
    del writer.root_object[NameObject('/AcroForm')]
with pdfplumber.open(WORK / 'source.pdf') as source:
    for number, (page, source_page, translation) in enumerate(zip(writer.pages, source.pages, translations, strict=True), 1):
        stream = ContentStream(page.get_contents(), writer)
        stream.operations = [(operands, op) for operands, op in stream.operations if op not in (b'Tj', b'TJ', b"'", b'"')]
        page.replace_contents(stream)
        memory = io.BytesIO()
        pdf = canvas.Canvas(memory, pagesize=(W, H), pageCompression=1)
        text_at(pdf, '沉浸感与虚拟世界', 90, 42, 20, BOLD, color=NAVY)
        title, body = translation
        if number == 1:
            text_at(pdf, title, W / 2, 224, 40, BOLD, True)
            text_at(pdf, body[0], W / 2, 267, 40, BOLD, True)
            text_at(pdf, body[1], W / 2, 312, 24, FONT, True)
            text_at(pdf, body[2], W / 2, 355, 20, FONT, True, (0.49, 0.49, 0.49))
        elif number == 24:
            text_at(pdf, title, W / 2, 267, 40, BOLD, True)
            text_at(pdf, body[0], W / 2, 312, 24, FONT, True)
        else:
            title_size = 40
            if pdfmetrics.stringWidth(title, BOLD, title_size) > 820:
                title_size *= 820 / pdfmetrics.stringWidth(title, BOLD, title_size)
            text_at(pdf, title, 73, 135, title_size, BOLD)
            if body:
                draw_bullets(pdf, source_page, body, number)
            draw_figure_labels(pdf, number)
        pdf.save()
        page.merge_page(PdfReader(memory).pages[0])
# 修改：将文档名称、语言和原有书签一起本地化。
writer.add_metadata({'/Title': '什么是虚拟现实（VR）？简史与三种错觉'})
writer.root_object[NameObject('/Lang')] = TextStringObject('zh-CN')
bookmark = writer.root_object['/Outlines']['/First']
bookmark[NameObject('/Title')] = TextStringObject('第 1 周·第 1 讲：什么是 VR？')
output = WORK.parent / 'W1 - L1 - What is VR_ (2)_中文版.pdf'
writer.write(output)
print(f'Wrote {len(writer.pages)} pages to {output}')
