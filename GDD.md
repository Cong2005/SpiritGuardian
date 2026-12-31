# GDD: Hộ Vệ Hợp Linh (tên tạm)

## 1. Tóm tắt
Game hành động 2.5D: thế giới 3D, nhân vật là sprite pixel chibi 2D. Người chơi thu phục quái vật, hợp thể với chúng và bảo vệ thành phố khỏi quái ác.

## 2. Phạm vi bản chơi thử
**Có:** 1 khu phố, 1 nhân vật chính, 3 quái thu phục được, 1 boss, menu, âm thanh cơ bản. Chơi đơn trên PC, khoảng 10–15 phút.

**Chưa làm:** online, thế giới mở, tiến hóa, trang bị, cửa hàng, hội thoại phân nhánh, mobile.

## 3. Vòng chơi
Quái xuất hiện → đánh cho yếu → thu phục → hợp thể → dùng chiêu mới dọn khu phố → đánh boss.

## 4. Điều khiển
| Phím | Hành động |
|---|---|
| WASD | Di chuyển |
| J | Đánh thường |
| K | Chiêu hợp thể |
| Space | Né |
| E | Thu phục |
| 1, 2, 3 | Đổi dạng hợp thể |
| Q | Giải hợp thể |

## 5. Chỉ số khởi điểm (chỉnh khi chơi thử)
- Người chơi: 100 máu, tốc độ 5, đánh 10, né có hồi 1 giây.
- Thu phục: quái còn dưới 30% máu thì đứng gần và giữ E 1,5 giây. Bị đánh trúng thì hủy.
- Hợp thể: giữ đến khi đổi dạng hoặc giải. Đổi dạng có hồi 3 giây.
- Hết máu thì chơi lại đợt hiện tại. Thành phố (trụ bảo vệ) có 500 máu, hỏng hết thì thua.

## 6. Quái thu phục được
Mỗi quái chỉ có **một** dạng hợp thể với nhân vật chính.

| Quái | Hành vi khi là địch | Dạng hợp thể | Chiêu (K), hồi chiêu |
|---|---|---|---|
| Cáo Lửa | Lao nhanh rồi cắn | Nhanh, tốc độ 6,5 | Lướt lửa xuyên địch, 4 giây |
| Rùa Đá | Chậm, máu dày | Giảm 40% sát thương, tốc độ 4 | Dậm đất làm choáng quanh mình, 6 giây |
| Chim Sét | Giữ khoảng cách, bắn | Đánh thường thành đánh xa | Sét lan 3 mục tiêu, 5 giây |

**Boss: Chúa Bóng Tối.** 600 máu, 3 đòn: lao thẳng, đập vùng (có vòng cảnh báo), gọi quái nhỏ khi còn 50% máu.

## 7. Màn chơi
Một khu phố có trụ bảo vệ ở giữa. 4 đợt quái, sau đó là boss. Cáo Lửa xuất hiện ở đợt 1, Rùa Đá đợt 2, Chim Sét đợt 3. Nếu chưa thu phục được thì quái đó còn quay lại ở đợt sau.

## 8. Đồ họa và âm thanh
- Sprite khoảng 64x64, đầu to, thân nhỏ, viền tối.
- Camera nghiêng khoảng 45 độ, không xoay. Sprite luôn quay mặt về camera.
- 4 hướng; hoạt ảnh: đứng, đi, đánh, trúng đòn.
- Cảnh vật: khối 3D đơn giản với texture pixel, lọc ảnh Point.
- Giai đoạn đầu dùng hình tạm. Asset tải về phải ghi nguồn và giấy phép.

## 9. Kỹ thuật
- Unity 6, URP, C#, Input System.
- Chỉ số quái và dạng hợp thể lưu bằng ScriptableObject.
- Thư mục: `Assets/_Game/{Scripts, Prefabs, Sprites, Data, Scenes, Audio}`.
