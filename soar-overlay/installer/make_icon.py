# 160th_SOAR 아이콘(app.ico) 생성 : 원형 레티클 모양 · 외부 라이브러리 없음
# 사용 : python make_icon.py app.ico
import math, struct, sys, zlib

FG = (0, 255, 170)
BG = (18, 26, 22)


def cover(x, y):
    """(x, y) : -1..1 좌표. 0~1 사이의 선 덮임 정도를 돌려줍니다."""
    r = math.hypot(x, y)
    ang = math.degrees(math.atan2(y, x)) % 360.0   # 0 = 3시, 시계 방향 (y 아래로)
    on = 0.0
    # 바깥 링 (3 · 6 · 9 · 12시는 비움, 위쪽 좌우는 점선)
    if abs(r - 0.66) < 0.055:
        if 12 < ang < 70 or 110 < ang < 168:
            on = 1.0
        elif 192 < ang < 258 or 282 < ang < 348:
            if int(ang / 11.0) % 2 == 0:
                on = 1.0
    # 중심 링 + 점
    if abs(r - 0.20) < 0.05 or r < 0.065:
        on = 1.0
    # 좌 / 우 / 위 조준선
    if abs(y) < 0.05 and 0.25 < abs(x) < 0.92:
        on = 1.0
    if abs(x) < 0.05 and -0.86 < y < -0.25:
        on = 1.0
    # 아래 점선
    if abs(x) < 0.04 and 0.30 < y < 0.92 and int((y - 0.30) / 0.11) % 2 == 0:
        on = 1.0
    return on


def render(n):
    ss = 4
    rows = []
    for py in range(n):
        row = bytearray([0])
        for px in range(n):
            acc = 0.0
            inside = 0
            for sy in range(ss):
                for sx in range(ss):
                    x = ((px + (sx + 0.5) / ss) / n) * 2 - 1
                    y = ((py + (sy + 0.5) / ss) / n) * 2 - 1
                    # 둥근 사각 배경
                    ax, ay = abs(x), abs(y)
                    rad = 0.30
                    dx, dy = max(ax - (1 - rad), 0), max(ay - (1 - rad), 0)
                    if math.hypot(dx, dy) <= rad:
                        inside += 1
                        acc += cover(x / 0.92, y / 0.92)
            tot = ss * ss
            a = inside / tot
            f = (acc / inside) if inside else 0.0
            col = [int(round(BG[i] + (FG[i] - BG[i]) * f)) for i in range(3)]
            row += bytes(col + [int(round(255 * a))])
        rows.append(bytes(row))
    raw = b''.join(rows)

    def chunk(tag, data):
        c = struct.pack('>I', len(data)) + tag + data
        return c + struct.pack('>I', zlib.crc32(tag + data) & 0xFFFFFFFF)

    return (b'\x89PNG\r\n\x1a\n'
            + chunk(b'IHDR', struct.pack('>IIBBBBB', n, n, 8, 6, 0, 0, 0))
            + chunk(b'IDAT', zlib.compress(raw, 9))
            + chunk(b'IEND', b''))


def main(out):
    sizes = [16, 24, 32, 48, 64, 256]
    pngs = [render(n) for n in sizes]
    head = struct.pack('<HHH', 0, 1, len(sizes))
    off = 6 + 16 * len(sizes)
    entries = b''
    for n, p in zip(sizes, pngs):
        entries += struct.pack('<BBBBHHII', n % 256, n % 256, 0, 0, 1, 32, len(p), off)
        off += len(p)
    open(out, 'wb').write(head + entries + b''.join(pngs))


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else 'app.ico')
