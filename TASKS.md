# TASKS

## Luật cho AI
1. Đọc `GDD.md` trước. Mỗi lần chỉ làm **một** nhiệm vụ.
2. Không thêm tính năng ngoài GDD. Thấy thiếu thông tin thì hỏi.
3. Làm xong: chạy thử, sửa hết lỗi trong Console, liệt kê file đã đổi và cách kiểm tra.
4. Không tự đánh dấu `[x]`. Người chơi thử xong mới đánh dấu và commit Git.

## Giai đoạn 0: Chuẩn bị (bạn làm, AI hướng dẫn)
- [x] **T0.** Tạo project Unity 6 URP, cài plugin Unity cho Antigravity, khởi tạo Git với `.gitignore` cho Unity.
  - Đạt khi: AI tạo được một khối Cube trong scene và đã commit.

## Giai đoạn 1: Di chuyển và chiến đấu (hình tạm)
- [x] **T1.** Di chuyển WASD, sprite tạm quay về camera, camera đi theo. *Đạt: đi mượt, sprite không méo.*
- [x] **T2.** Đánh thường (J), máu, sát thương, một bao cát để đánh. *Đạt: bao cát mất máu và biến mất.*
- [x] **T3.** Né (Space) và thanh máu người chơi. *Đạt: né có hồi 1 giây.*
- [x] **T4.** Một quái đuổi theo và tấn công. *Đạt: người chơi mất máu, chết thì chơi lại.*

## Giai đoạn 2: Thu phục và hợp thể
- [ ] **T5.** ScriptableObject cho dữ liệu quái, tạo Cáo Lửa. *Đạt: đổi số trong Inspector có tác dụng.*
- [ ] **T6.** Thu phục bằng E. *Đạt: đúng điều kiện ở mục 5 của GDD.*
- [ ] **T7.** Hợp thể và giải hợp thể với Cáo Lửa, chiêu lướt lửa. *Đạt: đổi sprite, tốc độ, chiêu, hồi chiêu.*
- [ ] **T8.** Thêm Rùa Đá. *Đạt: đủ hành vi địch và dạng hợp thể.*
- [ ] **T9.** Thêm Chim Sét, đổi dạng bằng 1/2/3. *Đạt: đổi qua lại không lỗi.*

**Mốc quan trọng:** chơi thử sau T9. Nếu hợp thể chưa vui, sửa ở đây trước khi làm tiếp.

## Giai đoạn 3: Màn chơi
- [ ] **T10.** Khu phố bằng khối đơn giản, trụ bảo vệ có máu. *Đạt: quái đánh được trụ, trụ hỏng thì thua.*
- [ ] **T11.** Hệ thống 4 đợt quái. *Đạt: đúng thứ tự ở mục 7.*
- [ ] **T12.** Boss Chúa Bóng Tối. *Đạt: đủ 3 đòn, hạ boss thì thắng.*

## Giai đoạn 4: Hoàn thiện
- [ ] **T13.** HUD: máu, máu trụ, hồi chiêu, dạng đang dùng.
- [ ] **T14.** Thay hình tạm bằng sprite thật, thêm hoạt ảnh 4 hướng.
- [ ] **T15.** Menu chính, tạm dừng, màn thắng/thua.
- [ ] **T16.** Âm thanh và hiệu ứng đánh trúng.
- [ ] **T17.** Build bản Windows, cho 2–3 người chơi thử và ghi góp ý.
