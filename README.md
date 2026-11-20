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

Bản web port lại logic trong `Assets/Scripts` (chim chịu trọng lực và nhảy, ống chạy sang trái và sinh ở độ cao ngẫu nhiên, +1 điểm khi qua khe, Game Over và chơi lại), với vài thay đổi:

- **Chim mới** tự vẽ bằng canvas (thân xanh ngọc, mào hồng, cánh vỗ động, mắt chéo khi thua)
- **Khó hơn bản Unity:** ống chạy nhanh hơn (7 thay vì 5) và tăng dần theo điểm tới 11, khe hẹp hơn, trọng lực nặng hơn
- Kỷ lục lưu trên trình duyệt, âm thanh, mây chạy nền, chơi được trên điện thoại

Muốn chỉnh độ khó, sửa object `CFG` ở đầu phần `<script>` trong `docs/index.html`.

## Chạy ở máy

```bash
cd docs
python3 -m http.server 8000
# mở http://localhost:8000
```
