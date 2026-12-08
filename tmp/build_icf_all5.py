from __future__ import annotations

from io import BytesIO
from pathlib import Path

from pypdf import PdfReader, PdfWriter
from reportlab.lib.colors import Color, black
from reportlab.pdfbase.pdfmetrics import stringWidth
from reportlab.pdfgen import canvas


ROOT = Path(__file__).resolve().parents[1]
SOURCE = Path(r"D:\sirens0\study\CAT204TC\CAT204TC_2627_Peer_Assessment_ICF_Form.pdf")
OUTPUT = Path(r"D:\sirens0\study\CAT204TC\Document\2468618_CAT204TC_ICF.pdf")

PAGE_WIDTH = 594.95996
PAGE_HEIGHT = 841.91998


TEAM_MEMBERS = [
    {
        "name": "Xing.Zhang",
        "id": "2363675",
        "self": False,
        "contribution": 5,
        "quality": 5,
        "teamwork": 5,
        "comment": "Led core integration and largest implementation load; coordinated merges and supported gameplay.",
    },
    {
        "name": "Jinyang.Li",
        "id": "2468618",
        "self": True,
        "contribution": 5,
        "quality": 5,
        "teamwork": 5,
        "comment": "Owned effects, UI/home/settings work, integration and debugging.",
    },
    {
        "name": "Xubei.Chen",
        "id": "2472774",
        "self": False,
        "contribution": 5,
        "quality": 5,
        "teamwork": 5,
        "comment": "Contributed consistently across agreed work and supported integration checks.",
    },
    {
        "name": "Yixiao.Tian",
        "id": "2037218",
        "self": False,
        "contribution": 5,
        "quality": 5,
        "teamwork": 5,
        "comment": "Contributed sound, UI and card work and participated in integration testing and team decisions.",
    },
]


def centered(c: canvas.Canvas, text: str, x0: float, x1: float, y: float, font: str, size: float) -> None:
    c.setFont(font, size)
    width = c.stringWidth(text, font, size)
    c.drawString((x0 + x1 - width) / 2, y, text)


def wrap_lines(text: str, font_name: str, size: float, max_width: float) -> list[str]:
    words = text.split()
    lines: list[str] = []
    current = ""
    for word in words:
        candidate = word if not current else f"{current} {word}"
        if stringWidth(candidate, font_name, size) <= max_width:
            current = candidate
        else:
            if current:
                lines.append(current)
            current = word
    if current:
        lines.append(current)
    return lines


def build_page_one() -> BytesIO:
    stream = BytesIO()
    c = canvas.Canvas(stream, pagesize=(PAGE_WIDTH, PAGE_HEIGHT))
    c.setFillColor(black)

    c.setFont("Helvetica", 10)
    c.drawString(196, 522.0, "Jinyang.Li")
    c.drawString(384, 522.0, "2468618")
    c.drawString(170, 504.0, "Group 5")

    c.showPage()
    c.save()
    stream.seek(0)
    return stream


def build_page_two() -> BytesIO:
    stream = BytesIO()
    c = canvas.Canvas(stream, pagesize=(PAGE_WIDTH, PAGE_HEIGHT))
    c.setFillColor(black)

    row_tops = [236.0, 268.0, 299.5, 331.0]
    col_name = (98.5, 170.5)
    col_id = (170.5, 224.0)
    col_self = (224.0, 259.7)
    score_columns = [(259.7, 321.2), (321.2, 361.0), (361.0, 434.0)]
    col_comment = (434.0, 518.6)

    for index, member in enumerate(TEAM_MEMBERS):
        top = row_tops[index]
        center_y = PAGE_HEIGHT - (top + 32.0 / 2) - 2.7

        centered(c, member["name"], col_name[0], col_name[1], center_y, "Helvetica-Bold", 7.6)

        c.setFillColor(Color(1.0, 0.90, 0.45))
        c.roundRect(col_id[0] + 2.0, PAGE_HEIGHT - top - 28.0, col_id[1] - col_id[0] - 4.0, 14.0, 2.0, fill=1, stroke=0)
        c.setFillColor(black)
        if member["id"]:
            centered(c, member["id"], col_id[0], col_id[1], center_y, "Helvetica", 7.6)
        else:
            centered(c, "ENTER ID", col_id[0], col_id[1], center_y + 0.2, "Helvetica-Bold", 5.8)

        if member["self"]:
            # The original checkbox is 9.7 pt square at x=235.1.
            x0 = 236.3
            x1 = 243.7
            y0 = PAGE_HEIGHT - (top + 13.6)
            y1 = PAGE_HEIGHT - (top + 6.0)
            c.setStrokeColor(black)
            c.setLineWidth(0.8)
            c.line(x0, y0, x1, y1)
            c.line(x0, y1, x1, y0)

        for score, (x0, x1) in zip(
            (member["contribution"], member["quality"], member["teamwork"]),
            score_columns,
        ):
            centered(c, str(score), x0, x1, center_y, "Helvetica-Bold", 9.0)

        comment_lines = wrap_lines(member["comment"], "Helvetica", 6.1, col_comment[1] - col_comment[0] - 5.0)
        c.setFont("Helvetica", 6.1)
        text_y = PAGE_HEIGHT - top - 7.5
        for line in comment_lines[:4]:
            c.drawString(col_comment[0] + 2.5, text_y, line)
            text_y -= 7.0

    # The signature is intentionally left blank for the student to sign.
    c.setFont("Helvetica", 9.2)
    c.drawString(286.0, 122.0, "7 December 2026")
    c.drawString(140.0, 94.0, "Jinyang.Li")
    c.drawString(330.0, 94.0, "2468618")

    c.showPage()
    c.save()
    stream.seek(0)
    return stream


def merge_pdf() -> None:
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    source = PdfReader(str(SOURCE))
    if len(source.pages) != 2:
        raise ValueError(f"Expected a two-page ICF form, found {len(source.pages)} pages.")

    overlays = [PdfReader(build_page_one()).pages[0], PdfReader(build_page_two()).pages[0]]
    writer = PdfWriter(clone_from=source)
    for page, overlay in zip(writer.pages, overlays):
        page.merge_page(overlay)

    with OUTPUT.open("wb") as file:
        writer.write(file)


def main() -> None:
    merge_pdf()
    print(f"Created: {OUTPUT}")
    print("ICF generated with the supplied names, IDs and ratings.")


if __name__ == "__main__":
    main()

