USE master;
GO

IF DB_ID(N'QuanLyThuVien') IS NULL
BEGIN
    CREATE DATABASE QuanLyThuVien;
END
GO

USE QuanLyThuVien;
GO

/* =========================================================
   2. TẠO CÁC BẢNG
   ========================================================= */

IF OBJECT_ID(N'dbo.DocGia', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocGia
    (
        MaDocGia INT IDENTITY(1,1) PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL,
        NgaySinh DATE NULL,
        GioiTinh NVARCHAR(10) NULL,
        DiaChi NVARCHAR(200) NULL,
        SDT VARCHAR(15) NULL,
        Email VARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.NhaXuatBan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhaXuatBan
    (
        MaNXB INT IDENTITY(1,1) PRIMARY KEY,
        TenNXB NVARCHAR(150) NOT NULL,
        DiaChi NVARCHAR(200) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.TacGia', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TacGia
    (
        MaTacGia INT IDENTITY(1,1) PRIMARY KEY,
        TenTacGia NVARCHAR(100) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.TheLoai', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TheLoai
    (
        MaTheLoai INT IDENTITY(1,1) PRIMARY KEY,
        TenTheLoai NVARCHAR(100) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        MaTK INT IDENTITY(1,1) PRIMARY KEY,
        TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
        MatKhau VARCHAR(100) NOT NULL,
        VaiTro NVARCHAR(20) NOT NULL,
        MaDocGia INT NOT NULL,

        CONSTRAINT FK_TaiKhoan_DocGia
            FOREIGN KEY (MaDocGia)
            REFERENCES dbo.DocGia(MaDocGia),

        CONSTRAINT CK_TaiKhoan_VaiTro
            CHECK (VaiTro IN (N'Admin', N'Librarian', N'User'))
    );
END
GO

IF OBJECT_ID(N'dbo.Sach', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sach
    (
        MaSach INT IDENTITY(1,1) PRIMARY KEY,
        TenSach NVARCHAR(200) NOT NULL,
        MaTacGia INT NOT NULL,
        MaNXB INT NOT NULL,
        MaTheLoai INT NOT NULL,
        SoLuong INT NOT NULL,
        SoLuongCon INT NOT NULL,
        NamXuatBan DATE NULL,

        CONSTRAINT FK_Sach_TacGia
            FOREIGN KEY (MaTacGia)
            REFERENCES dbo.TacGia(MaTacGia),

        CONSTRAINT FK_Sach_NhaXuatBan
            FOREIGN KEY (MaNXB)
            REFERENCES dbo.NhaXuatBan(MaNXB),

        CONSTRAINT FK_Sach_TheLoai
            FOREIGN KEY (MaTheLoai)
            REFERENCES dbo.TheLoai(MaTheLoai),

        CONSTRAINT CK_Sach_SoLuong
            CHECK (SoLuong >= 0 AND SoLuongCon >= 0
                   AND SoLuongCon <= SoLuong)
    );
END
GO

IF OBJECT_ID(N'dbo.PhieuMuon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhieuMuon
    (
        MaPM INT IDENTITY(1,1) PRIMARY KEY,
        MaDocGia INT NOT NULL,
        NgayMuon DATE NOT NULL,
        HanTra DATE NOT NULL,
        TrangThai NVARCHAR(30) NULL,

        CONSTRAINT FK_PhieuMuon_DocGia
            FOREIGN KEY (MaDocGia)
            REFERENCES dbo.DocGia(MaDocGia)
    );
END
GO

IF OBJECT_ID(N'dbo.ChiTietPhieuMuon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietPhieuMuon
    (
        MaPM INT NOT NULL,
        MaSach INT NOT NULL,
        SoLuong INT NULL DEFAULT 1,

        CONSTRAINT PK_ChiTietPhieuMuon
            PRIMARY KEY (MaPM, MaSach),

        CONSTRAINT FK_ChiTietPhieuMuon_PhieuMuon
            FOREIGN KEY (MaPM)
            REFERENCES dbo.PhieuMuon(MaPM),

        CONSTRAINT FK_ChiTietPhieuMuon_Sach
            FOREIGN KEY (MaSach)
            REFERENCES dbo.Sach(MaSach)
    );
END
GO

IF OBJECT_ID(N'dbo.PhieuTra', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhieuTra
    (
        MaPT INT IDENTITY(1,1) PRIMARY KEY,
        MaPM INT NOT NULL UNIQUE,
        NgayTra DATE NOT NULL,
        TienPhat DECIMAL(18,2) NULL DEFAULT 0,

        CONSTRAINT FK_PhieuTra_PhieuMuon
            FOREIGN KEY (MaPM)
            REFERENCES dbo.PhieuMuon(MaPM)
    );
END
GO

/* =========================================================
   3. DỮ LIỆU THỂ LOẠI
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.TheLoai)
BEGIN
    INSERT INTO dbo.TheLoai (TenTheLoai)
    VALUES
        (N'Văn học'),
        (N'Khoa học'),
        (N'Công nghệ thông tin'),
        (N'Kỹ năng sống'),
        (N'Lịch sử');
END
GO

/* =========================================================
   4. DỮ LIỆU TÁC GIẢ
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.TacGia)
BEGIN
    INSERT INTO dbo.TacGia (TenTacGia)
    VALUES
        (N'Nguyễn Nhật Ánh'),
        (N'Nam Cao'),
        (N'Tô Hoài'),
        (N'J. K. Rowling'),
        (N'George Orwell'),
        (N'Nguyễn Du'),
        (N'Yuval Noah Harari'),
        (N'Richard Feynman'),
        (N'Robert C. Martin'),
        (N'Dale Carnegie');
END
GO

/* =========================================================
   5. DỮ LIỆU NHÀ XUẤT BẢN
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.NhaXuatBan)
BEGIN
    INSERT INTO dbo.NhaXuatBan (TenNXB, DiaChi)
    VALUES
        (N'NXB Trẻ', N'TP. Hồ Chí Minh'),
        (N'NXB Kim Đồng', N'Hà Nội'),
        (N'NXB Giáo dục Việt Nam', N'Hà Nội'),
        (N'NXB Tổng hợp TP. Hồ Chí Minh', N'TP. Hồ Chí Minh'),
        (N'NXB Lao động', N'Hà Nội'),
        (N'NXB Thế Giới', N'Hà Nội'),
        (N'NXB Khoa học và Kỹ thuật', N'Hà Nội'),
        (N'NXB Văn học', N'Hà Nội');
END
GO

/* =========================================================
   6. TẠO 100 ĐẦU SÁCH
   5 thể loại x 20 tên sách = 100 đầu sách
   Số lượng mỗi đầu sách: từ 20 đến 100
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.Sach)
BEGIN
    DECLARE @TenSachMau TABLE
    (
        STT INT IDENTITY(1,1),
        Ten NVARCHAR(150)
    );

    INSERT INTO @TenSachMau (Ten)
    VALUES
        (N'Những ngày thơ ấu'),
        (N'Con đường mùa hè'),
        (N'Bầu trời tuổi trẻ'),
        (N'Người bạn đặc biệt'),
        (N'Cuộc hành trình'),
        (N'Bí mật phía sau'),
        (N'Ngày mới bắt đầu'),
        (N'Ngôi nhà nhỏ'),
        (N'Chuyến đi xa'),
        (N'Ánh sáng cuối đường'),
        (N'Khoảng trời riêng'),
        (N'Những điều giản dị'),
        (N'Thời gian và ký ức'),
        (N'Bước chân đầu tiên'),
        (N'Vùng đất mới'),
        (N'Câu chuyện cuộc đời'),
        (N'Giấc mơ xanh'),
        (N'Điều chưa kể'),
        (N'Con người và thế giới'),
        (N'Khám phá tương lai');

    ;WITH DanhSachSach AS
    (
        SELECT
            tl.MaTheLoai,
            tl.TenTheLoai,
            tm.Ten,
            ROW_NUMBER() OVER
            (
                ORDER BY tl.MaTheLoai, tm.STT
            ) AS STT
        FROM dbo.TheLoai tl
        CROSS JOIN @TenSachMau tm
    ),
    DanhSachTacGia AS
    (
        SELECT
            MaTacGia,
            ROW_NUMBER() OVER (ORDER BY MaTacGia) AS STT
        FROM dbo.TacGia
    ),
    DanhSachNXB AS
    (
        SELECT
            MaNXB,
            ROW_NUMBER() OVER (ORDER BY MaNXB) AS STT
        FROM dbo.NhaXuatBan
    )
    INSERT INTO dbo.Sach
    (
        TenSach,
        MaTacGia,
        MaNXB,
        MaTheLoai,
        SoLuong,
        SoLuongCon,
        NamXuatBan
    )
    SELECT
        CONCAT(ds.TenTheLoai, N' - ', ds.Ten),
        tg.MaTacGia,
        nxb.MaNXB,
        ds.MaTheLoai,
        20 + ((ds.STT * 7) % 81),
        20 + ((ds.STT * 7) % 81),
        DATEFROMPARTS(2015 + (ds.STT % 10), 1, 1)
    FROM DanhSachSach ds
    INNER JOIN DanhSachTacGia tg
        ON tg.STT = ((ds.STT - 1) % 10) + 1
    INNER JOIN DanhSachNXB nxb
        ON nxb.STT = ((ds.STT - 1) % 8) + 1;
END
GO

/* =========================================================
   7. TẠO 16 TÀI KHOẢN VÀ 16 HỒ SƠ ĐỘC GIẢ
   1 Admin, 5 Librarian, 10 User
   ========================================================= */

DECLARE @TaiKhoanMau TABLE
(
    TenDangNhap VARCHAR(50),
    MatKhau VARCHAR(100),
    VaiTro NVARCHAR(20),
    HoTen NVARCHAR(100),
    GioiTinh NVARCHAR(10)
);

INSERT INTO @TaiKhoanMau
VALUES
('admin',   'Admin@123',      N'Admin',     N'Nguyễn Văn Admin', N'Nam'),

('thuthu1', 'Librarian@123',  N'Librarian', N'Nguyễn Văn Thủ Thư 1', N'Nam'),
('thuthu2', 'Librarian@123',  N'Librarian', N'Trần Thị Thủ Thư 2', N'Nữ'),
('thuthu3', 'Librarian@123',  N'Librarian', N'Lê Văn Thủ Thư 3', N'Nam'),
('thuthu4', 'Librarian@123',  N'Librarian', N'Phạm Thị Thủ Thư 4', N'Nữ'),
('thuthu5', 'Librarian@123',  N'Librarian', N'Hoàng Văn Thủ Thư 5', N'Nam'),

('user1',  'User@123', N'User', N'Nguyễn Văn Độc Giả 1', N'Nam'),
('user2',  'User@123', N'User', N'Trần Thị Độc Giả 2', N'Nữ'),
('user3',  'User@123', N'User', N'Lê Văn Độc Giả 3', N'Nam'),
('user4',  'User@123', N'User', N'Phạm Thị Độc Giả 4', N'Nữ'),
('user5',  'User@123', N'User', N'Hoàng Văn Độc Giả 5', N'Nam'),
('user6',  'User@123', N'User', N'Võ Thị Độc Giả 6', N'Nữ'),
('user7',  'User@123', N'User', N'Đặng Văn Độc Giả 7', N'Nam'),
('user8',  'User@123', N'User', N'Bùi Thị Độc Giả 8', N'Nữ'),
('user9',  'User@123', N'User', N'Đỗ Văn Độc Giả 9', N'Nam'),
('user10', 'User@123', N'User', N'Ngô Thị Độc Giả 10', N'Nữ');

/* Dùng CURSOR để mỗi tài khoản liên kết đúng hồ sơ độc giả */
DECLARE
    @TenDangNhap VARCHAR(50),
    @MatKhau VARCHAR(100),
    @VaiTro NVARCHAR(20),
    @HoTen NVARCHAR(100),
    @GioiTinh NVARCHAR(10),
    @MaDocGiaMoi INT,
    @So INT;

SET @So = 0;

DECLARE CurTaiKhoan CURSOR LOCAL FAST_FORWARD FOR
SELECT TenDangNhap, MatKhau, VaiTro, HoTen, GioiTinh
FROM @TaiKhoanMau;

OPEN CurTaiKhoan;

FETCH NEXT FROM CurTaiKhoan
INTO @TenDangNhap, @MatKhau, @VaiTro, @HoTen, @GioiTinh;

WHILE @@FETCH_STATUS = 0
BEGIN
    /* Chỉ thêm tài khoản nếu chưa tồn tại */
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.TaiKhoan
        WHERE TenDangNhap = @TenDangNhap
    )
    BEGIN
        SET @So = @So + 1;

        INSERT INTO dbo.DocGia
        (
            HoTen,
            NgaySinh,
            GioiTinh,
            DiaChi,
            SDT,
            Email
        )
        VALUES
        (
            @HoTen,
            DATEFROMPARTS(2000 + (@So % 6), 1 + (@So % 12), 1 + (@So % 27)),
            @GioiTinh,
            N'Địa chỉ mẫu số ' + CAST(@So AS NVARCHAR(10)),
            '090000' + RIGHT('000' + CAST(@So AS VARCHAR(3)), 3),
            'nguoidung' + CAST(@So AS VARCHAR(2)) + '@example.com'
        );

        SET @MaDocGiaMoi = SCOPE_IDENTITY();

        INSERT INTO dbo.TaiKhoan
        (
            TenDangNhap,
            MatKhau,
            VaiTro,
            MaDocGia
        )
        VALUES
        (
            @TenDangNhap,
            @MatKhau,
            @VaiTro,
            @MaDocGiaMoi
        );
    END

    FETCH NEXT FROM CurTaiKhoan
    INTO @TenDangNhap, @MatKhau, @VaiTro, @HoTen, @GioiTinh;
END

CLOSE CurTaiKhoan;
DEALLOCATE CurTaiKhoan;
GO

/* =========================================================
   8. TẠO DỮ LIỆU MƯỢN SÁCH MẪU
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.PhieuMuon)
BEGIN
    DECLARE @MaDG1 INT;
    DECLARE @MaDG2 INT;
    DECLARE @MaDG3 INT;
    DECLARE @MaPM1 INT;
    DECLARE @MaPM2 INT;
    DECLARE @MaPM3 INT;
    DECLARE @MaSach1 INT;
    DECLARE @MaSach2 INT;
    DECLARE @MaSach3 INT;

    SELECT @MaDG1 = MaDocGia
    FROM dbo.TaiKhoan
    WHERE TenDangNhap = 'user1';

    SELECT @MaDG2 = MaDocGia
    FROM dbo.TaiKhoan
    WHERE TenDangNhap = 'user2';

    SELECT @MaDG3 = MaDocGia
    FROM dbo.TaiKhoan
    WHERE TenDangNhap = 'user3';

    SELECT TOP 1 @MaSach1 = MaSach
    FROM dbo.Sach
    ORDER BY MaSach;

    SELECT TOP 1 @MaSach2 = MaSach
    FROM dbo.Sach
    WHERE MaSach > @MaSach1
    ORDER BY MaSach;

    SELECT TOP 1 @MaSach3 = MaSach
    FROM dbo.Sach
    WHERE MaSach > @MaSach2
    ORDER BY MaSach;

    INSERT INTO dbo.PhieuMuon
    (MaDocGia, NgayMuon, HanTra, TrangThai)
    VALUES
    (@MaDG1, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, 115, GETDATE()), N'Đang mượn');

    SET @MaPM1 = SCOPE_IDENTITY();

    INSERT INTO dbo.ChiTietPhieuMuon (MaPM, MaSach, SoLuong)
    VALUES (@MaPM1, @MaSach1, 1);

    INSERT INTO dbo.PhieuMuon
    (MaDocGia, NgayMuon, HanTra, TrangThai)
    VALUES
    (@MaDG2, DATEADD(DAY, -20, GETDATE()), DATEADD(DAY, 100, GETDATE()), N'Đang mượn');

    SET @MaPM2 = SCOPE_IDENTITY();

    INSERT INTO dbo.ChiTietPhieuMuon (MaPM, MaSach, SoLuong)
    VALUES (@MaPM2, @MaSach2, 1);

    INSERT INTO dbo.PhieuMuon
    (MaDocGia, NgayMuon, HanTra, TrangThai)
    VALUES
    (@MaDG3, DATEADD(DAY, -30, GETDATE()), DATEADD(DAY, 90, GETDATE()), N'Đã trả');

    SET @MaPM3 = SCOPE_IDENTITY();

    INSERT INTO dbo.ChiTietPhieuMuon (MaPM, MaSach, SoLuong)
    VALUES (@MaPM3, @MaSach3, 1);

    INSERT INTO dbo.PhieuTra (MaPM, NgayTra, TienPhat)
    VALUES (@MaPM3, DATEADD(DAY, -2, GETDATE()), 0);
END
GO