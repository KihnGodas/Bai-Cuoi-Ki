import re
import sys
from pathlib import Path

from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK, WD_LINE_SPACING
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

SRC = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(__file__).with_name("BaoCaoThucTap_FinalGem.md")
DST = Path(sys.argv[2]) if len(sys.argv) > 2 else SRC.with_suffix(".docx")

BODY_FONT = "Times New Roman"
CODE_FONT = "Consolas"
BLACK = RGBColor(0, 0, 0)

INLINE = re.compile(r"(\*\*.+?\*\*|`[^`]+`|\*[^*]+\*)")


def set_run_font(run, name=BODY_FONT, size=None, bold=None, italic=None, color=BLACK):
    run.font.name = name
    rpr = run._element.get_or_add_rPr()
    rfonts = rpr.find(qn("w:rFonts"))
    if rfonts is None:
        rfonts = OxmlElement("w:rFonts")
        rpr.append(rfonts)
    for attr in ("w:ascii", "w:hAnsi", "w:eastAsia", "w:cs"):
        rfonts.set(qn(attr), name)
    if size is not None:
        run.font.size = Pt(size)
    if bold is not None:
        run.bold = bold
    if italic is not None:
        run.italic = italic
    if color is not None:
        run.font.color.rgb = color


def add_inline(paragraph, text, size=13, base_bold=False, base_italic=False, font=BODY_FONT):
    parts = INLINE.split(text)
    for part in parts:
        if not part:
            continue
        bold = base_bold
        italic = base_italic
        f = font
        content = part
        if part.startswith("**") and part.endswith("**") and len(part) > 4:
            content = part[2:-2]
            bold = True
        elif part.startswith("`") and part.endswith("`") and len(part) > 2:
            content = part[1:-1]
            f = CODE_FONT
        elif part.startswith("*") and part.endswith("*") and len(part) > 2:
            content = part[1:-1]
            italic = True
        run = paragraph.add_run(content)
        set_run_font(run, name=f, size=size, bold=bold, italic=italic)


def style_paragraph(p, align=WD_ALIGN_PARAGRAPH.JUSTIFY, before=0, after=6, line=1.5, keep_next=False):
    pf = p.paragraph_format
    p.alignment = align
    pf.space_before = Pt(before)
    pf.space_after = Pt(after)
    if line == 1.0:
        pf.line_spacing_rule = WD_LINE_SPACING.SINGLE
    else:
        pf.line_spacing = line
    pf.keep_with_next = keep_next


def add_heading(doc, text, level):
    p = doc.add_paragraph()
    if level == 1:
        style_paragraph(p, WD_ALIGN_PARAGRAPH.CENTER, before=0, after=12, line=1.5, keep_next=True)
        run = p.add_run(text)
        set_run_font(run, size=18, bold=True)
    elif level == 2:
        centered = bool(re.match(r"^(LỜI|MỤC|DANH|TÀI)", text))
        style_paragraph(p, WD_ALIGN_PARAGRAPH.CENTER if centered else WD_ALIGN_PARAGRAPH.LEFT,
                        before=12, after=8, line=1.5, keep_next=True)
        run = p.add_run(text)
        set_run_font(run, size=15, bold=True)
    elif level == 3:
        style_paragraph(p, WD_ALIGN_PARAGRAPH.LEFT, before=10, after=6, line=1.5, keep_next=True)
        run = p.add_run(text)
        set_run_font(run, size=14, bold=True)
    else:
        style_paragraph(p, WD_ALIGN_PARAGRAPH.LEFT, before=8, after=4, line=1.5, keep_next=True)
        run = p.add_run(text)
        set_run_font(run, size=13, bold=True, italic=True)
    return p


def add_paragraph(doc, text):
    p = doc.add_paragraph()
    stripped = text.strip()
    if stripped.startswith("> "):
        style_paragraph(p, WD_ALIGN_PARAGRAPH.CENTER, after=8, line=1.5)
        add_inline(p, stripped[2:], size=12, base_italic=True)
    elif re.match(r"^\*Hình .+\*$", stripped):
        style_paragraph(p, WD_ALIGN_PARAGRAPH.CENTER, after=8, line=1.5)
        add_inline(p, stripped, size=12, base_italic=True)
    else:
        style_paragraph(p, WD_ALIGN_PARAGRAPH.JUSTIFY, after=6, line=1.5)
        add_inline(p, text, size=13)
    return p


def add_bullet(doc, text, level=0):
    style = "List Bullet" if level == 0 else "List Bullet 2"
    try:
        p = doc.add_paragraph(style=style)
    except KeyError:
        p = doc.add_paragraph(style="List Bullet")
    style_paragraph(p, WD_ALIGN_PARAGRAPH.JUSTIFY, after=4, line=1.5)
    add_inline(p, text, size=13)


def add_code(doc, lines):
    for line in lines:
        p = doc.add_paragraph()
        style_paragraph(p, WD_ALIGN_PARAGRAPH.LEFT, after=0, line=1.0)
        run = p.add_run(line if line else " ")
        set_run_font(run, name=CODE_FONT, size=9)
    spacer = doc.add_paragraph()
    style_paragraph(spacer, after=4, line=1.0)


def add_table(doc, rows):
    header = [c.strip() for c in rows[0].strip().strip("|").split("|")]
    body = []
    for row in rows[1:]:
        cells = [c.strip() for c in row.strip().strip("|").split("|")]
        if all(re.fullmatch(r":?-+:?", c) for c in cells if c):
            continue
        body.append(cells)
    table = doc.add_table(rows=1 + len(body), cols=len(header))
    table.style = "Table Grid"
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    for j, text in enumerate(header):
        cell = table.rows[0].cells[j]
        cell.text = ""
        p = cell.paragraphs[0]
        style_paragraph(p, WD_ALIGN_PARAGRAPH.CENTER, after=2, line=1.0)
        add_inline(p, text, size=11, base_bold=True)
    # repeat header row on page breaks
    trPr = table.rows[0]._tr.get_or_add_trPr()
    tblHeader = OxmlElement("w:tblHeader")
    tblHeader.set(qn("w:val"), "true")
    trPr.append(tblHeader)
    for i, row in enumerate(body):
        for j in range(len(header)):
            text = row[j] if j < len(row) else ""
            cell = table.rows[i + 1].cells[j]
            cell.text = ""
            p = cell.paragraphs[0]
            style_paragraph(p, WD_ALIGN_PARAGRAPH.LEFT, after=2, line=1.0)
            add_inline(p, text, size=11)
    spacer = doc.add_paragraph()
    style_paragraph(spacer, after=6, line=1.0)


def add_page_number_footer(section):
    footer = section.footer
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run()
    set_run_font(run, size=11)
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = "PAGE"
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run._r.append(fld_begin)
    run._r.append(instr)
    run._r.append(fld_end)


def add_toc(doc):
    p = doc.add_paragraph()
    style_paragraph(p, WD_ALIGN_PARAGRAPH.LEFT, after=6, line=1.5)
    run = p.add_run()
    set_run_font(run, size=13)
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = r'TOC \o "1-3" \h \z \u'
    fld_sep = OxmlElement("w:fldChar")
    fld_sep.set(qn("w:fldCharType"), "separate")
    placeholder = OxmlElement("w:t")
    placeholder.text = "Bấm chuột phải vào đây → Update Field để tạo mục lục tự động."
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run._r.append(fld_begin)
    run._r.append(instr)
    run._r.append(fld_sep)
    run._r.append(placeholder)
    run._r.append(fld_end)


def build_cover(doc, block_lines):
    title = None
    topic = None
    meta = []
    place = None
    for line in block_lines:
        s = line.strip()
        if not s:
            continue
        if s.startswith("# "):
            title = s[2:].strip()
        elif s.startswith("**Đề tài") or s.startswith("Đề tài"):
            topic = s.strip("*")
        elif ":" in s and not s.startswith("Hà Nội"):
            meta.append(s.strip("*"))
        elif s.startswith("Hà Nội"):
            place = s

    def center(text, size, bold=False, italic=False, before=0, after=0):
        p = doc.add_paragraph()
        style_paragraph(p, WD_ALIGN_PARAGRAPH.CENTER, before=before, after=after, line=1.3)
        run = p.add_run(text)
        set_run_font(run, size=size, bold=bold, italic=italic)

    center("HỌC VIỆN CÔNG NGHỆ BƯU CHÍNH VIỄN THÔNG", 14, bold=True, before=24)
    center("[LOGO HỌC VIỆN]", 11, italic=True, before=18, after=24)
    center(title or "BÁO CÁO THỰC TẬP CHUYÊN SÂU", 24, bold=True, before=36, after=18)
    if topic:
        center(topic, 15, bold=True, before=12, after=48)
    for line in meta:
        center(line, 13, before=2)
    for _ in range(8):
        center("", 13)
    if place:
        center(place, 13, bold=True)


def main():
    text = SRC.read_text(encoding="utf-8")
    blocks = text.split("<!-- break -->")

    doc = Document()
    section = doc.sections[0]
    section.page_width = Cm(21)
    section.page_height = Cm(29.7)
    section.left_margin = Cm(3)
    section.right_margin = Cm(2)
    section.top_margin = Cm(2)
    section.bottom_margin = Cm(2)
    section.different_first_page_header_footer = True
    add_page_number_footer(section)

    normal = doc.styles["Normal"]
    normal.font.name = BODY_FONT
    normal.font.size = Pt(13)
    rpr = normal.element.get_or_add_rPr()
    rfonts = rpr.find(qn("w:rFonts"))
    if rfonts is None:
        rfonts = OxmlElement("w:rFonts")
        rpr.append(rfonts)
    for attr in ("w:ascii", "w:hAnsi", "w:eastAsia", "w:cs"):
        rfonts.set(qn(attr), BODY_FONT)

    build_cover(doc, blocks[0].splitlines())
    doc.add_page_break()

    for bi, block in enumerate(blocks[1:]):
        lines = block.splitlines()
        i = 0
        in_code = False
        code_lines = []
        table_rows = []
        while i < len(lines):
            line = lines[i]
            stripped = line.strip()

            if in_code:
                if stripped.startswith("```"):
                    in_code = False
                    add_code(doc, code_lines)
                    code_lines = []
                else:
                    code_lines.append(line.rstrip("\n"))
                i += 1
                continue

            if stripped.startswith("```"):
                in_code = True
                code_lines = []
                i += 1
                continue

            if stripped.startswith("|"):
                table_rows.append(stripped)
                i += 1
                continue
            elif table_rows:
                add_table(doc, table_rows)
                table_rows = []

            if not stripped:
                i += 1
                continue

            if stripped.startswith("#"):
                match = re.match(r"^(#{1,4})\s+(.*)$", stripped)
                if match:
                    add_heading(doc, match.group(2).strip(), len(match.group(1)))
                    if match.group(2).strip() == "MỤC LỤC":
                        add_toc(doc)
                i += 1
                continue

            if re.match(r"^[-*]\s+", stripped):
                indent = len(line) - len(line.lstrip())
                add_bullet(doc, re.sub(r"^[-*]\s+", "", stripped), 1 if indent >= 2 else 0)
                i += 1
                continue

            add_paragraph(doc, stripped)
            i += 1

        if table_rows:
            add_table(doc, table_rows)
        if code_lines:
            add_code(doc, code_lines)

        if bi < len(blocks) - 2:
            doc.add_page_break()

    props = doc.core_properties
    props.title = "Báo cáo thực tập chuyên sâu - Final Gem"
    props.author = "Final Gem"
    doc.save(DST)
    print("Saved", DST)


if __name__ == "__main__":
    main()
