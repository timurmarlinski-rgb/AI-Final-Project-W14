"""Export a log Markdown file to PDF with headless Microsoft Edge. Usage: py Logs/export_pdf.py Logs/Image_Prompt_Log/Image_Log.md Image_log.pdf
shortcut: handles only the Markdown the project logs use (headings, tables, fenced code, lists, bold, code, links, images)."""
import html, re, subprocess, sys, pathlib

EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
CSS = """body{font-family:Segoe UI,Arial,sans-serif;font-size:10.5pt;line-height:1.4;margin:0 8mm;color:#111}
h1{font-size:18pt;border-bottom:2px solid #333}h2{font-size:14pt;border-bottom:1px solid #999;margin-top:1.4em}h3{font-size:12pt}
table{border-collapse:collapse;width:100%;margin:.6em 0;page-break-inside:auto}tr{page-break-inside:avoid}
td,th{border:1px solid #888;padding:3px 5px;vertical-align:top;font-size:9pt}th{background:#eee}
pre{background:#f4f4f4;border:1px solid #ccc;padding:6px;white-space:pre-wrap;word-break:break-word;font-size:8.5pt}
code{font-family:Consolas,monospace;font-size:9pt;background:#f4f4f4}img{max-width:100%;max-height:120mm}
blockquote{border-left:3px solid #aaa;margin-left:0;padding-left:8px;color:#444}"""


def inline(s, base):
    s = html.escape(s, quote=False)
    s = re.sub(r"!\[([^\]]*)\]\(([^)]+)\)", lambda m: f'<img alt="{m[1]}" src="{(base / m[2]).as_uri()}">', s)
    s = re.sub(r"\[([^\]]+)\]\(([^)]+)\)", r'<a href="\2">\1</a>', s)
    s = re.sub(r"`([^`]+)`", r"<code>\1</code>", s)
    s = re.sub(r"\*\*([^*]+)\*\*", r"<b>\1</b>", s)
    s = re.sub(r"(?<![\w*])_([^_]+)_(?![\w*])", r"<i>\1</i>", s)
    return s


def convert(text, base):
    out, lines, i = [], text.splitlines(), 0
    while i < len(lines):
        ln = lines[i]
        if ln.startswith("```"):
            j = i + 1
            while j < len(lines) and not lines[j].startswith("```"):
                j += 1
            out.append("<pre>" + html.escape("\n".join(lines[i + 1:j])) + "</pre>")
            i = j + 1
            continue
        if ln.startswith("<!--"):
            while i < len(lines) and "-->" not in lines[i]:
                i += 1
            i += 1
            continue
        m = re.match(r"(#{1,6}) (.*)", ln)
        if m:
            n = len(m[1]); out.append(f"<h{n}>{inline(m[2], base)}</h{n}>"); i += 1; continue
        if ln.startswith("|"):
            rows = []
            while i < len(lines) and lines[i].startswith("|"):
                rows.append(lines[i]); i += 1
            cells = lambda r: [c.strip() for c in re.split(r"(?<!\\)\|", r.strip())[1:-1]]
            t = ["<table>"]
            for k, r in enumerate(rows):
                if k == 1 and re.match(r"^\|[\s:|-]+\|$", r.strip()):
                    continue
                tag = "th" if k == 0 else "td"
                t.append("<tr>" + "".join(f"<{tag}>{inline(c, base)}</{tag}>" for c in cells(r)) + "</tr>")
            out.append("".join(t) + "</table>"); continue
        if re.match(r"\s*([-*]|\d+\.) ", ln):
            tag = "ol" if re.match(r"\s*\d+\.", ln) else "ul"
            items = []
            while i < len(lines) and re.match(r"\s*([-*]|\d+\.) ", lines[i]):
                items.append("<li>" + inline(re.sub(r"\s*([-*]|\d+\.) ", "", lines[i], count=1), base) + "</li>"); i += 1
            out.append(f"<{tag}>{''.join(items)}</{tag}>"); continue
        if ln.startswith(">"):
            out.append("<blockquote>" + inline(ln.lstrip("> "), base) + "</blockquote>"); i += 1; continue
        if ln.strip() in ("---", "***"):
            out.append("<hr>"); i += 1; continue
        if ln.strip():
            para = []
            while i < len(lines) and lines[i].strip() and not re.match(r"(#|\||```|\s*([-*]|\d+\.) |>)", lines[i]):
                para.append(lines[i]); i += 1
            out.append("<p>" + inline(" ".join(para), base) + "</p>"); continue
        i += 1
    return "\n".join(out)


def to_pdf(html_text, out_pdf):
    tmp = pathlib.Path(out_pdf).with_suffix(".tmp.html")
    tmp.write_text(f"<!DOCTYPE html><html><head><meta charset='utf-8'><style>{CSS}</style></head><body>{html_text}</body></html>", encoding="utf-8")
    subprocess.run([EDGE, "--headless", "--disable-gpu", "--no-pdf-header-footer", f"--print-to-pdf={pathlib.Path(out_pdf).resolve()}", tmp.resolve().as_uri()], check=True, timeout=120)
    tmp.unlink()
    assert pathlib.Path(out_pdf).stat().st_size > 1000, "PDF looks empty"


if __name__ == "__main__":
    src = pathlib.Path(sys.argv[1])
    base = pathlib.Path(sys.argv[3]) if len(sys.argv) > 3 else src.parent
    to_pdf(convert(src.read_text(encoding="utf-8-sig"), base.resolve()), sys.argv[2])
    print("ok", sys.argv[2])
