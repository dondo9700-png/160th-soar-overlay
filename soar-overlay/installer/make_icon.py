# TOPGUN 아이콘(app.ico) 생성 : topgun_emblem.png (256x256 · 동그랗게 뚫린 PNG) 에서
# 16 · 24 · 32 · 48 · 64 · 128 · 256 크기 프레임을 만들어 하나의 .ico 로 묶습니다.
# 사용 : python make_icon.py [app.ico]   (Pillow 필요)
import io, os, struct, sys
from PIL import Image, ImageDraw, ImageEnhance

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, 'topgun_emblem.png')


def circle_mask(size, ss=4):
    m = Image.new('L', (size * ss, size * ss), 0)
    ImageDraw.Draw(m).ellipse((0, 0, size * ss - 1, size * ss - 1), fill=255)
    return m.resize((size, size), Image.LANCZOS)


def make_frame(base, size):
    rgb = base.convert('RGB').resize((size, size), Image.LANCZOS)
    if size <= 32:
        # 작은 크기(트레이·작업표시줄)에서도 잘 보이게 살짝 밝게 + 금색 테두리
        rgb = ImageEnhance.Brightness(ImageEnhance.Contrast(rgb).enhance(1.15)).enhance(1.22)
    elif size <= 64:
        rgb = ImageEnhance.Brightness(ImageEnhance.Contrast(rgb).enhance(1.06)).enhance(1.08)
    rgba = rgb.convert('RGBA')
    rgba.putalpha(circle_mask(size))
    if size <= 32:
        s = 4
        rim = Image.new('RGBA', (size * s, size * s), (0, 0, 0, 0))
        ImageDraw.Draw(rim).ellipse((0, 0, size * s - 1, size * s - 1),
                                    outline=(232, 196, 96, 255), width=max(1, int(size * s * 0.055)))
        rgba = Image.alpha_composite(rgba, rim.resize((size, size), Image.LANCZOS))
    return rgba


def main(out):
    base = Image.open(SRC).convert('RGBA')
    sizes = [16, 24, 32, 48, 64, 128, 256]
    pngs = []
    for sz in sizes:
        b = io.BytesIO()
        make_frame(base, sz).save(b, 'PNG', optimize=True)
        pngs.append((sz, b.getvalue()))
    head = struct.pack('<HHH', 0, 1, len(pngs))
    off = 6 + 16 * len(pngs)
    entries = b''
    data = b''
    for sz, p in pngs:
        entries += struct.pack('<BBBBHHII', sz if sz < 256 else 0, sz if sz < 256 else 0,
                               0, 0, 1, 32, len(p), off)
        off += len(p)
        data += p
    with open(out, 'wb') as f:
        f.write(head + entries + data)


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, 'app.ico'))
