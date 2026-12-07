
USE QuanLyThuVien;
GO

-- =========================================
-- 1. THEM 5 THE LOAI
-- =========================================

INSERT INTO TheLoai (TenTheLoai)
VALUES
(N'Công nghệ thông tin'),
(N'Kinh tế - Quản trị'),
(N'Văn học'),
(N'Khoa học - Đời sống'),
(N'Kỹ năng sống');
GO

-- =========================================
-- 2. THEM 20 TAC GIA
-- =========================================

INSERT INTO TacGia (TenTacGia)
VALUES
(N'Nguyễn Nhật Ánh'),
(N'Tô Hoài'),
(N'Nam Cao'),
(N'Nguyễn Du'),
(N'Nguyễn Đình Thi'),
(N'Nguyễn Văn A'),
(N'Trần Văn B'),
(N'Lê Minh C'),
(N'Phạm Văn D'),
(N'Hoàng Văn E'),
(N'Nguyễn Kim F'),
(N'Trần Minh G'),
(N'Lê Hoàng H'),
(N'Phạm Minh I'),
(N'Đặng Văn K'),
(N'Vũ Minh L'),
(N'Bùi Thanh M'),
(N'Đỗ Văn N'),
(N'Ngô Minh P'),
(N'Mai Văn Q');
GO

-- =========================================
-- 3. THEM 10 NHA XUAT BAN
-- =========================================

INSERT INTO NhaXuatBan (TenNXB, DiaChi)
VALUES
(N'Nhà xuất bản Giáo dục Việt Nam', N'Hà Nội'),
(N'Nhà xuất bản Trẻ', N'TP. Hồ Chí Minh'),
(N'Nhà xuất bản Kim Đồng', N'Hà Nội'),
(N'Nhà xuất bản Tổng hợp TP.HCM', N'TP. Hồ Chí Minh'),
(N'Nhà xuất bản Lao động', N'Hà Nội'),
(N'Nhà xuất bản Văn học', N'Hà Nội'),
(N'Nhà xuất bản Thông tin và Truyền thông', N'Hà Nội'),
(N'Nhà xuất bản Khoa học và Kỹ thuật', N'Hà Nội'),
(N'Nhà xuất bản Đại học Quốc gia', N'TP. Hồ Chí Minh'),
(N'Nhà xuất bản Phụ nữ Việt Nam', N'Hà Nội');
GO

-- =========================================
-- 4. THEM 100 SACH
-- MaTacGia: 1-20
-- MaNXB: 1-10
-- MaTheLoai: 1-5
-- SoLuong: 10-100
-- =========================================

INSERT INTO Sach
(
    TenSach,
    MaTacGia,
    MaNXB,
    MaTheLoai,
    NamXuatBan,
    SoLuong,
    SoLuongCon
)
VALUES
-- THE LOAI 1: CONG NGHE THONG TIN
(N'Lập trình C# cơ bản', 6, 7, 1, 2023, 50, 50),
(N'Lập trình C# nâng cao', 7, 7, 1, 2024, 40, 40),
(N'Nhập môn lập trình C++', 8, 8, 1, 2022, 60, 60),
(N'Lập trình hướng đối tượng', 9, 9, 1, 2023, 35, 35),
(N'Cơ sở dữ liệu SQL Server', 10, 7, 1, 2024, 70, 70),
(N'Thiết kế website HTML CSS', 11, 7, 1, 2023, 45, 45),
(N'Lập trình Java căn bản', 12, 8, 1, 2022, 30, 30),
(N'Python cho người mới bắt đầu', 13, 9, 1, 2024, 80, 80),
(N'Mạng máy tính căn bản', 14, 8, 1, 2021, 55, 55),
(N'An toàn thông tin', 15, 7, 1, 2023, 25, 25),
(N'Phân tích thiết kế hệ thống', 16, 9, 1, 2022, 40, 40),
(N'Trí tuệ nhân tạo nhập môn', 17, 8, 1, 2024, 65, 65),
(N'Phát triển ứng dụng di động', 18, 7, 1, 2023, 35, 35),
(N'Cấu trúc dữ liệu và giải thuật', 19, 9, 1, 2022, 90, 90),
(N'Hệ điều hành máy tính', 20, 8, 1, 2021, 50, 50),
(N'Quản trị mạng Windows', 6, 7, 1, 2023, 20, 20),
(N'Linux căn bản', 7, 8, 1, 2022, 45, 45),
(N'Kiểm thử phần mềm', 8, 9, 1, 2024, 30, 30),
(N'Đồ họa máy tính', 9, 7, 1, 2023, 60, 60),
(N'Điện toán đám mây', 10, 8, 1, 2024, 75, 75),

-- THE LOAI 2: KINH TE - QUAN TRI
(N'Nguyên lý kế toán', 11, 1, 2, 2022, 50, 50),
(N'Quản trị doanh nghiệp', 12, 5, 2, 2023, 40, 40),
(N'Kinh tế vi mô', 13, 9, 2, 2021, 60, 60),
(N'Kinh tế vĩ mô', 14, 9, 2, 2022, 35, 35),
(N'Marketing căn bản', 15, 5, 2, 2024, 70, 70),
(N'Quản trị nhân sự', 16, 5, 2, 2023, 45, 45),
(N'Tài chính doanh nghiệp', 17, 1, 2, 2022, 30, 30),
(N'Khởi nghiệp kinh doanh', 18, 4, 2, 2024, 80, 80),
(N'Quản trị chiến lược', 19, 5, 2, 2021, 55, 55),
(N'Phân tích báo cáo tài chính', 20, 1, 2, 2023, 25, 25),
(N'Kinh doanh quốc tế', 6, 9, 2, 2022, 40, 40),
(N'Quản lý dự án', 7, 5, 2, 2024, 65, 65),
(N'Nguyên lý ngân hàng', 8, 1, 2, 2023, 35, 35),
(N'Thương mại điện tử', 9, 7, 2, 2022, 90, 90),
(N'Quản trị bán hàng', 10, 5, 2, 2021, 50, 50),
(N'Luật kinh tế căn bản', 11, 1, 2, 2023, 20, 20),
(N'Quản trị chất lượng', 12, 5, 2, 2022, 45, 45),
(N'Kinh tế học ứng dụng', 13, 9, 2, 2024, 30, 30),
(N'Quản lý chuỗi cung ứng', 14, 5, 2, 2023, 60, 60),
(N'Phương pháp nghiên cứu kinh tế', 15, 9, 2, 2024, 75, 75),

-- THE LOAI 3: VAN HOC
(N'Mắt biếc', 1, 2, 3, 2019, 50, 50),
(N'Tôi thấy hoa vàng trên cỏ xanh', 1, 2, 3, 2018, 40, 40),
(N'Cho tôi xin một vé đi tuổi thơ', 1, 2, 3, 2020, 60, 60),
(N'Kính vạn hoa', 1, 2, 3, 2017, 35, 35),
(N'Dế Mèn phiêu lưu ký', 2, 3, 3, 2019, 70, 70),
(N'Tắt đèn', 3, 6, 3, 2020, 45, 45),
(N'Chí Phèo', 3, 6, 3, 2018, 30, 30),
(N'Truyện Kiều', 4, 6, 3, 2021, 80, 80),
(N'Những người khốn khổ', 5, 6, 3, 2022, 55, 55),
(N'Đồi gió hú', 6, 6, 3, 2023, 25, 25),
(N'Nhà giả kim', 7, 2, 3, 2020, 40, 40),
(N'Đắc nhân tâm', 8, 2, 3, 2021, 65, 65),
(N'Bố già', 9, 6, 3, 2019, 35, 35),
(N'Không gia đình', 10, 6, 3, 2022, 90, 90),
(N'Cuốn theo chiều gió', 11, 6, 3, 2021, 50, 50),
(N'Ông già và biển cả', 12, 6, 3, 2020, 20, 20),
(N'Những tấm lòng cao cả', 13, 3, 3, 2023, 45, 45),
(N'Rừng Na Uy', 14, 2, 3, 2022, 30, 30),
(N'Bắt trẻ đồng xanh', 15, 6, 3, 2021, 60, 60),
(N'Chiến tranh và hòa bình', 16, 6, 3, 2024, 75, 75),

-- THE LOAI 4: KHOA HOC - DOI SONG
(N'Vũ trụ trong vỏ hạt dẻ', 17, 8, 4, 2020, 50, 50),
(N'Lược sử thời gian', 18, 8, 4, 2021, 40, 40),
(N'Khoa học vui', 19, 1, 4, 2022, 60, 60),
(N'Bí mật của nước', 20, 8, 4, 2023, 35, 35),
(N'Sinh học đại cương', 6, 1, 4, 2022, 70, 70),
(N'Hóa học căn bản', 7, 1, 4, 2023, 45, 45),
(N'Vật lý hiện đại', 8, 8, 4, 2021, 30, 30),
(N'Thiên văn học nhập môn', 9, 8, 4, 2024, 80, 80),
(N'Địa lý thế giới', 10, 1, 4, 2022, 55, 55),
(N'Môi trường và phát triển', 11, 8, 4, 2023, 25, 25),
(N'Dinh dưỡng khoa học', 12, 10, 4, 2021, 40, 40),
(N'Chăm sóc sức khỏe gia đình', 13, 10, 4, 2022, 65, 65),
(N'Khám phá đại dương', 14, 3, 4, 2023, 35, 35),
(N'Khủng long và thế giới cổ đại', 15, 3, 4, 2020, 90, 90),
(N'Bách khoa động vật', 16, 3, 4, 2021, 50, 50),
(N'Bách khoa thực vật', 17, 3, 4, 2022, 20, 20),
(N'Khoa học khí hậu', 18, 8, 4, 2024, 45, 45),
(N'Những phát minh vĩ đại', 19, 3, 4, 2023, 30, 30),
(N'Con người và tự nhiên', 20, 10, 4, 2022, 60, 60),
(N'Khám phá thế giới', 6, 3, 4, 2024, 75, 75),

-- THE LOAI 5: KY NANG SONG
(N'Đắc nhân tâm thực hành', 7, 2, 5, 2020, 50, 50),
(N'Tư duy nhanh và chậm', 8, 2, 5, 2021, 40, 40),
(N'Tuổi trẻ đáng giá bao nhiêu', 9, 2, 5, 2022, 60, 60),
(N'Đời ngắn đừng ngủ dài', 10, 2, 5, 2023, 35, 35),
(N'7 thói quen hiệu quả', 11, 5, 5, 2022, 70, 70),
(N'Người giàu có nhất thành Babylon', 12, 2, 5, 2023, 45, 45),
(N'Bí mật tư duy triệu phú', 13, 2, 5, 2021, 30, 30),
(N'Quẳng gánh lo đi và vui sống', 14, 2, 5, 2024, 80, 80),
(N'Không bao giờ là thất bại', 15, 2, 5, 2022, 55, 55),
(N'Đi tìm lẽ sống', 16, 2, 5, 2023, 25, 25),
(N'Atomic Habits', 17, 2, 5, 2021, 40, 40),
(N'Thói quen thành công', 18, 2, 5, 2022, 65, 65),
(N'Kỹ năng giao tiếp hiệu quả', 19, 5, 5, 2023, 35, 35),
(N'Kỹ năng làm việc nhóm', 20, 5, 5, 2022, 90, 90),
(N'Quản lý thời gian', 6, 5, 5, 2021, 50, 50),
(N'Tư duy phản biện', 7, 9, 5, 2023, 20, 20),
(N'Kỹ năng thuyết trình', 8, 5, 5, 2022, 45, 45),
(N'Vượt qua trì hoãn', 9, 2, 5, 2024, 30, 30),
(N'Bí quyết học tập hiệu quả', 10, 1, 5, 2023, 60, 60),
(N'Phát triển bản thân mỗi ngày', 11, 2, 5, 2024, 75, 75);
GO

-- =========================================
-- 5. THEM 10 HO SO DOC GIA
-- =========================================

INSERT INTO DocGia
(
    HoTen,
    NgaySinh,
    GioiTinh,
    DiaChi,
    SDT,
    Email
)
VALUES
(N'Nguyễn Văn An', '2004-05-12', N'Nam', N'TP. Hồ Chí Minh', '0900000001', 'an01@example.com'),
(N'Trần Thị Bình', '2003-08-20', N'Nữ', N'TP. Hồ Chí Minh', '0900000002', 'binh02@example.com'),
(N'Lê Minh Cường', '2005-01-15', N'Nam', N'Đồng Nai', '0900000003', 'cuong03@example.com'),
(N'Phạm Thị Dung', '2004-11-25', N'Nữ', N'Bình Dương', '0900000004', 'dung04@example.com'),
(N'Hoàng Quốc Huy', '2003-03-10', N'Nam', N'Long An', '0900000005', 'huy05@example.com'),
(N'Võ Ngọc Lan', '2005-06-18', N'Nữ', N'TP. Hồ Chí Minh', '0900000006', 'lan06@example.com'),
(N'Đặng Thanh Minh', '2004-09-22', N'Nam', N'Tây Ninh', '0900000007', 'minh07@example.com'),
(N'Bùi Thảo My', '2003-12-05', N'Nữ', N'Vũng Tàu', '0900000008', 'my08@example.com'),
(N'Đỗ Thành Nam', '2005-02-14', N'Nam', N'TP. Hồ Chí Minh', '0900000009', 'nam09@example.com'),
(N'Ngô Phương Oanh', '2004-07-30', N'Nữ', N'Đồng Nai', '0900000010', 'oanh10@example.com');
GO

-- =========================================
-- 6. THEM 1 TAI KHOAN ADMIN
-- =========================================

INSERT INTO TaiKhoan
(
    TenDangNhap,
    MatKhau,
    VaiTro
)
VALUES
('admin', '123456', N'Admin');
GO

-- =========================================
-- 7. THEM 5 TAI KHOAN THU THU
-- =========================================

INSERT INTO TaiKhoan
(
    TenDangNhap,
    MatKhau,
    VaiTro
)
VALUES
('thuthu01', '123456', N'Librarian'),
('thuthu02', '123456', N'Librarian'),
('thuthu03', '123456', N'Librarian'),
('thuthu04', '123456', N'Librarian'),
('thuthu05', '123456', N'Librarian');
GO
