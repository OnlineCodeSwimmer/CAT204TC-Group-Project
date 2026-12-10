import json
from pathlib import Path
from xml.sax.saxutils import escape

from PIL import Image, ImageChops
from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER
from reportlab.lib.pagesizes import A3, A4, landscape
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.utils import ImageReader
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas
from reportlab.platypus import Paragraph, Table, TableStyle

from pypdf import PdfReader

WORK = Path(__file__).parent
OUTPUT = WORK.parent / 'CAT204TC_2627_CW_Assessment_Brief (3)_中文版.pdf'
pdfmetrics.registerFont(TTFont('YaHei', 'C:/Windows/Fonts/msyh.ttc'))
pdfmetrics.registerFont(TTFont('YaHeiBold', 'C:/Windows/Fonts/msyhbd.ttc'))
pdfmetrics.registerFontFamily('YaHei', normal='YaHei', bold='YaHeiBold')
NAVY = colors.HexColor('#0C1B49')
INK = colors.HexColor('#17243A')
MUTED = colors.HexColor('#47566E')
BORDER = colors.HexColor('#C9D4E4')
TINT = colors.HexColor('#EFF4FC')
WHITE = colors.white
MARGIN = 46
LOGO = Image.open(WORK / 'brand-1.png').convert('RGB')
LOGO = LOGO.crop((0, 0, LOGO.width, 320))
logo_bounds = ImageChops.difference(LOGO, Image.new('RGB', LOGO.size, 'white')).getbbox()
LOGO = LOGO.crop(logo_bounds)
MARK = ImageReader(LOGO)
STYLES = {
    'body': ParagraphStyle('body', fontName='YaHei', fontSize=10.5, leading=17, textColor=INK, wordWrap='CJK'),
    'title': ParagraphStyle('title', fontName='YaHeiBold', fontSize=23, leading=31, textColor=NAVY, wordWrap='CJK'),
    'section': ParagraphStyle('section', fontName='YaHeiBold', fontSize=13, leading=19, textColor=NAVY, wordWrap='CJK'),
    'detail': ParagraphStyle('detail', fontName='YaHei', fontSize=9.5, leading=15, textColor=MUTED, wordWrap='CJK'),
    'small': ParagraphStyle('small', fontName='YaHei', fontSize=9.7, leading=15, textColor=INK, wordWrap='CJK'),
    'cell': ParagraphStyle('cell', fontName='YaHei', fontSize=11, leading=16, textColor=INK, wordWrap='CJK'),
    'criterion': ParagraphStyle('criterion', fontName='YaHeiBold', fontSize=11, leading=16, textColor=NAVY, wordWrap='CJK'),
    'center': ParagraphStyle('center', fontName='YaHeiBold', fontSize=10.5, leading=15, textColor=NAVY, alignment=TA_CENTER),
    'thead': ParagraphStyle('thead', fontName='YaHeiBold', fontSize=10.5, leading=15, textColor=WHITE, alignment=TA_CENTER),
}
pdf = canvas.Canvas(str(OUTPUT), pagesize=A4, pageCompression=1)
pdf.setTitle('CAT204TC 高级游戏开发 | 课程作业说明')
rubrics = json.loads((WORK / 'rubrics.json').read_text(encoding='utf-8'))
page_number = 0


def start_page(size, bookmark, section):
    global page_number
    page_number += 1
    w, h = size
    left = 35 if w > h else MARGIN
    pdf.setPageSize(size)
    pdf.bookmarkPage(bookmark)
    pdf.addOutlineEntry(section, bookmark)
    pdf.drawImage(MARK, left, h - 61, width=157, height=157 * LOGO.height / LOGO.width, preserveAspectRatio=True, mask='auto')
    pdf.setFont('YaHei', 9)
    pdf.setFillColor(MUTED)
    pdf.drawRightString(w - left, h - 54, 'CAT204TC  /  课程作业说明')
    pdf.setStrokeColor(BORDER)
    pdf.setLineWidth(0.6)
    pdf.line(left, h - 74, w - left, h - 74)
    pdf.line(left, 43, w - left, 43)
    pdf.drawString(left, 27, 'CAT204TC  高级游戏开发')
    pdf.drawRightString(w - left, 27, str(page_number))
    return h - 92


def flow(value, y, style='body', gap=5, left=MARGIN, width=A4[0]-2*MARGIN):
    block = Paragraph(value, STYLES[style])
    _, height = block.wrap(width, 900)
    assert y - height >= 49, (page_number, y, height, value)
    block.drawOn(pdf, left, y - height)
    return y - height - gap


def bullet(value, y, gap=4, indent=0):
    left = MARGIN + indent
    pdf.setFillColor(NAVY)
    pdf.circle(left + 3, y - 9, 1.25, fill=1, stroke=0)
    return flow(value, y, gap=gap, left=left + 13, width=A4[0] - MARGIN - left - 13)


def panel(value, y, style='body', left=MARGIN, width=A4[0]-2*MARGIN, gap=11):
    block = Paragraph(value, STYLES[style])
    _, height = block.wrap(width - 24, 900)
    bottom = y - height - 18
    assert bottom >= 49, (page_number, bottom, value)
    pdf.setFillColor(TINT)
    pdf.roundRect(left, bottom, width, height + 18, 5, fill=1, stroke=0)
    block.drawOn(pdf, left + 12, bottom + 9)
    return bottom - gap


# 新增：翻译项目要求、学习成果、截止时间、互评规则和四项提交物。
y = start_page(A4, 'overview', '项目与考核要求')
y = flow('高级游戏开发课程作业说明', y, 'title', 8)
y = flow('<b>专业</b>　艺术、技术与娱乐及当代创业（文学学士）<br/>BA Arts, Technology and Entertainment with Contemporary Entrepreneurialism<br/><b>课程代码</b>　CAT204TC　　<b>作业</b>　实践项目　　<b>占课程总评</b>　100%', y, 'detail', 9)
y = panel('<b>课堂最终互试玩</b>　第一学期第 13 周<br/><b>最终提交</b>　2026 年 12 月 11 日（星期五，第 13 周）23:59', y)
y = flow('学习成果', y, 'section', 3)
y = flow('<b>A.</b> 以证据说明你理解游戏设计制作及行业开发实践。<br/><b>B.</b> 运用游戏设计流程制作一个简短的演示项目。<br/><b>C.</b> 展示游戏设计软件的实际应用能力。', y, gap=9)
y = flow('项目说明', y, 'section', 3)
y = flow('以 3-4 人为一组，设计并开发一个小型游戏的垂直切片（vertical slice），以体现对学习成果 A、B 和 C 的应用。', y, gap=5)
y = flow('每周实验课构成项目的制作流程。从第 1 周组队与快速原型，到第 13 周打磨与最终互试玩，每次实验课都会为同一个团队项目增加一个系统，课程没有另设作业项目。每周成果用于过程反馈，不单独计分，也是开发日志的原始素材。跳过实验课的团队将没有素材可写。', y, gap=5)
y = flow('游戏必须满足以下三项设计要求，并在开发日志中为每一项提供证据。', y, gap=2)
y = bullet('至少有一处合理使用设计模式（单例 Singleton、观察者 Observer 或状态 State），说明为什么适合实际情境，以及为什么不构成反模式。', y, 3)
y = bullet('至少有一个用于玩法反馈的自定义着色器或材质效果，例如受击闪烁、溶解或全息效果。', y, 3)
y = bullet('至少有一次基于结构化试玩证据的平衡性迭代，并留下记录。', y, 5)
flow('<b>无需打包构建版本。</b>提交 Unity 项目和完整游戏实录。', y)
pdf.showPage()

y = start_page(A4, 'submission', '贡献互评与提交要求')
y = flow('贡献互评与提交要求', y, 'title', 8)
y = flow('贡献互评（标准模式）', y, 'section', 3)
y = flow('每名学生以保密方式给所有组员（包括自己）评分，满分 5 分，最低 1 分。评分依据为贡献与投入、工作质量、团队协作与沟通三项。', y)
y = panel('<b>个人贡献系数（ICF）</b> = 个人平均互评分 ÷ 团队平均评分<br/>计算结果限制在 0.8 至 1.2。', y, 'small', gap=7)
y = flow('团队部分的成绩乘以个人 ICF，个人部分成绩直接计入。如果所有成员贡献相同，大家的 ICF 都为 1.0，成绩不受影响。不提交互评表的学生视为贡献与其他组员相同（ICF = 1.0），同时失去申诉权。教师会依据 Git 提交历史、会议记录等独立证据复核异常情况，并可调整 ICF。若证据表明某组员搭便车，教师可对其单独评分。', y, gap=9)
y = flow('提交内容', y, 'section', 4)
y = flow('<b>第 1 项　游戏项目（20%）</b><br/>提交 Unity 项目。', y, gap=6)
y = flow('<b>第 2 项　完整游戏实录（10%）</b><br/>提交一段展示从开局到胜利或失败的完整核心循环的视频，格式可为 .mp4、.mov 或类似格式。<br/>文件名 <b>TeamNumber_CAT204TC_Video.mp4</b>', y, gap=6)
y = flow('<b>第 3 项　开发日志（45%）</b><br/>见下一页的章节清单与文件命名要求。', y)
pdf.showPage()

y = start_page(A4, 'components', '开发日志与个人技术贡献')
y = flow('开发日志与个人技术贡献', y, 'title', 8)
y = flow('第 3 项　开发日志（45%）', y, 'section', 3)
y = flow('提交一个 .docx 文档，汇总团队每周的设计成果，并附一页索引。所有适用章节都须齐全，且能追溯到相应周次的实验课或研讨课成果。下列章节为示例，可根据实际游戏类型和设计调整。', y, gap=8)
items = [
    '概念与筛选（第 1 周：设计冲刺，决定保留、转向或放弃）',
    '核心循环（第 2 周）',
    '关卡设计（第 3 周：区域、引导、盲测试玩记录）',
    '叙事与对话（第 4 周的提纲，以及第 11 周的 10 节点图）',
    '设计模式决策（第 5 周：评审）',
    '物品栏系统（第 6 周）',
    '视觉风格与材质效果（第 7 周与第 10 周）',
    '平衡性与试玩（第 8 周：测试计划、平衡性笔记、试玩报告、迭代计划和缺陷清单）',
    'AI 辅助工作流程（第 9 周：评审报告、团队 AI 使用规范）',
    '回合制战斗（第 12 周：分析）',
    '打磨决策（第 13 周：保留 KEEP、微调 RETUNE 或删减 CUT，并附证据）',
]
for i, item in enumerate(items, 1):
    y = flow(f'<b>{i}.</b>　{item}', y, gap=3, left=MARGIN + 5, width=A4[0]-2*MARGIN-5)
y = flow('文件名 <b>TeamNumber_CAT204TC_Journal.docx</b>', y, 'small', 13)
y = flow('第 4 项　个人技术贡献（25%）', y, 'section', 3)
y = bullet('撰写一份 <b>800-1000 词</b>的个人技术说明，描述本人负责的系统、关键技术决策及解决的问题，并附代码片段。', y)
y = bullet('以 Git 提交历史及贡献互评作为个人贡献的证据。贡献互评须本人通过 Learning Mall 单独提交。', y)
flow('文件名 <b>Your Student Number_CAT204TC_Report.docx</b>', y, 'small')
pdf.showPage()

# 修改：将原稿跨页的评分表重新合并，每张表保留全部 10 个分数档位。
grades = ['100', '90-99', '80-89', '70-79', '60-69', '50-59', '40-49', '35-39', '30-34', '0-29']
for rubric in rubrics:
    size = landscape(A3)
    w, h = size
    left = 35
    width = w - 2 * left
    number = rubric['number']
    module = rubric['title']
    y = start_page(size, 'rubric-' + number, '评分标准｜' + module)
    y = flow('评分标准｜' + module, y, 'title', 5, left, width)
    context = '学习成果 ' + rubric['outcome'] + '　　占课程总评 ' + rubric['share']
    y = flow(context, y, 'detail', 13, left, width)
    headers = ['评分维度', '权重', *grades]
    rows = [[Paragraph(escape(cell), STYLES['thead']) for cell in headers]]
    for row in rubric['rows']:
        assert len(row) == 12, row
        cells = []
        for index, value in enumerate(row):
            style = ['criterion', 'center'][index] if index < 2 else 'cell'
            cells.append(Paragraph(escape(value).replace('\n', '<br/>'), STYLES[style]))
        rows.append(cells)
    table = Table(rows, colWidths=[110, 45] + [(width - 155) / 10] * 10, repeatRows=1)
    table.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), NAVY),
        ('BACKGROUND', (0, 1), (1, -1), TINT),
        ('ROWBACKGROUNDS', (2, 1), (-1, -1), [WHITE, colors.HexColor('#F8FAFE')]),
        ('GRID', (0, 0), (-1, -1), 0.45, BORDER),
        ('VALIGN', (0, 0), (-1, -1), 'TOP'),
        ('TOPPADDING', (0, 0), (-1, -1), 8),
        ('BOTTOMPADDING', (0, 0), (-1, -1), 9),
        ('LEFTPADDING', (0, 0), (-1, -1), 5),
        ('RIGHTPADDING', (0, 0), (-1, -1), 5),
    ]))
    _, table_height = table.wrap(width, h)
    assert y - table_height >= 50, (module, y, table_height)
    table.drawOn(pdf, left, y - table_height)
    print(module, 'table height', round(table_height))
    pdf.showPage()

# 新增：翻译总评公式及第 13 周课堂互试玩的成绩上限规则。
y = start_page(A4, 'weighting', '权重与总评计算')
y = flow('权重与总评计算', y, 'title', 9)
y = flow('本作业占课程总评的 100%。', y, gap=10)
y = bullet('第 1 项（20%）　游戏项目（G_game）', y, 8)
y = bullet('第 2 项（10%）　完整游戏实录（G_video）', y, 8)
y = bullet('第 3 项（45%）　开发日志（G_journal）', y, 8)
y = bullet('第 4 项（25%）　个人技术贡献（G_individual）', y, 13)
y = panel('<b>最终成绩</b><br/>ICF × (0.20 × G_game + 0.10 × G_video + 0.45 × G_journal)<br/>+ 0.25 × G_individual', y, gap=10)
y = flow('<b>ICF</b> = 个人平均互评分 ÷ 团队平均评分，结果限制在 0.8 至 1.2。', y, gap=16)
y = flow('第 13 周课堂最终互试玩', y, 'section', 4)
flow('课堂最终互试玩是必做里程碑。必须把游戏交给另一组试玩，过程不提供玩法说明。未在课堂上展示的团队，第 1 项（游戏项目）的得分最高为该项满分的 50%。', y)
pdf.showPage()
pdf.save()
assert len(PdfReader(OUTPUT).pages) == 8
print(OUTPUT)
