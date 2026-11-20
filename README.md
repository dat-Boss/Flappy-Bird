# Flappy-Bird

This is the first game I have made! ^^

## Chơi trên web

👉 **https://dat-boss.github.io/Flappy-Bird/**

Bay bằng **Space**, **click chuột** hoặc **chạm màn hình**. Phím **M** để bật/tắt âm thanh.

## Cấu trúc

| Thư mục   | Nội dung |
|-----------|----------|
| `Assets/` | Project Unity gốc (scripts C#, scene, prefab, sprite) |
| `docs/`   | Bản web (HTML5 Canvas + JavaScript), được GitHub Pages phục vụ |

Bản web port lại đúng logic trong `Assets/Scripts`:

- `BirdScript` → trọng lực `9.81 × 4.5`, lực nhảy `20`
- `PipeMoveScript` → ống chạy sang trái với tốc độ `5`
- `PipeSpawnScript` → sinh ống mỗi `2` giây, độ cao ngẫu nhiên
- `PipeMiddleScript` / `LogicScript` → +1 điểm khi bay qua khe, màn hình Game Over và nút chơi lại

Bản web có thêm: kỷ lục được lưu trên trình duyệt, âm thanh, mây chạy nền, chim nghiêng theo vận tốc và chơi được trên điện thoại.

## Chạy ở máy

```bash
cd docs
python3 -m http.server 8000
# mở http://localhost:8000
```
