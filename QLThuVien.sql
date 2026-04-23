-- ==========================================================
-- DATABASE: QLThuVien (Optimized Version)
-- ==========================================================

USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'QLThuVien')
BEGIN
    ALTER DATABASE QLThuVien SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLThuVien;
END
GO

CREATE DATABASE QLThuVien;
GO
USE QLThuVien;
GO

SET DATEFORMAT DMY;
GO

-- ==========================================================
-- 1. TABLES (OPTIMIZED DATA TYPES)
-- ==========================================================

CREATE TABLE NHOMNGUOIDUNG
(
    id INT IDENTITY PRIMARY KEY,
    MaNhomNguoiDung AS ('NND' + RIGHT('000'+CAST(id AS VARCHAR),3)) PERSISTED,
    TenNhomNguoiDung NVARCHAR(100) NOT NULL
);

CREATE TABLE CHUCNANG
(
    id INT IDENTITY PRIMARY KEY,
    MaChucNang AS ('CN' + RIGHT('000'+CAST(id AS VARCHAR),3)) PERSISTED,
    TenChucNang NVARCHAR(50),
    TenManHinh NVARCHAR(100)
);

CREATE TABLE PHANQUYEN
(
    idNhomNguoiDung INT,
    idChucNang INT,
    PRIMARY KEY(idNhomNguoiDung,idChucNang),
    FOREIGN KEY(idNhomNguoiDung) REFERENCES NHOMNGUOIDUNG ON DELETE CASCADE,
    FOREIGN KEY(idChucNang) REFERENCES CHUCNANG ON DELETE CASCADE
);

CREATE TABLE NGUOIDUNG
(
    id INT IDENTITY PRIMARY KEY,
    MaNguoiDung AS ('ND'+RIGHT('0000'+CAST(id AS VARCHAR),4)) PERSISTED,
    TenNguoiDung NVARCHAR(100),
    NgaySinh DATETIME,
    ChucVu NVARCHAR(50),
    TenDangNhap VARCHAR(100) UNIQUE,
    MatKhau VARCHAR(256),
    idNhomNguoiDung INT REFERENCES NHOMNGUOIDUNG
);

CREATE TABLE THELOAI
(
    id INT IDENTITY PRIMARY KEY,
    MaTheLoai AS ('TL'+RIGHT('0000'+CAST(id AS VARCHAR),4)) PERSISTED,
    TenTheLoai NVARCHAR(100)
);

CREATE TABLE TUASACH
(
    id INT IDENTITY PRIMARY KEY,
    MaTuaSach AS ('TS'+RIGHT('0000'+CAST(id AS VARCHAR),4)) PERSISTED,
    TenTuaSach NVARCHAR(200),
	HinhAnh VARBINARY(MAX),
    MoTa NVARCHAR(500),
    idTheLoai INT REFERENCES THELOAI
);

CREATE TABLE TACGIA
(
    id INT IDENTITY PRIMARY KEY,
    MaTacGia AS ('TG'+RIGHT('0000'+CAST(id AS VARCHAR),4)) PERSISTED,
    TenTacGia NVARCHAR(100)
);

CREATE TABLE CT_TACGIA
(
    idTacGia INT,
    idTuaSach INT,
    PRIMARY KEY(idTacGia,idTuaSach),
    FOREIGN KEY(idTacGia) REFERENCES TACGIA ON DELETE CASCADE,
    FOREIGN KEY(idTuaSach) REFERENCES TUASACH ON DELETE CASCADE
);

CREATE TABLE LOAIDOCGIA
(
    id INT IDENTITY PRIMARY KEY,
    TenLoaiDocGia NVARCHAR(100)
);

CREATE TABLE DOCGIA
(
    id INT IDENTITY PRIMARY KEY,
    MaDocGia AS ('DG'+RIGHT('0000'+CAST(id AS VARCHAR),4)) PERSISTED,
    TenDocGia NVARCHAR(100),
    NgaySinh DATETIME,
	SoDienThoai VARCHAR(15),
    DiaChi NVARCHAR(200),
    Email VARCHAR(100),
    NgayLapThe DATETIME,
    NgayHetHan DATETIME,
    idLoaiDocGia INT REFERENCES LOAIDOCGIA,
    TongNoHienTai INT DEFAULT 0 CHECK(TongNoHienTai >=0),
    idNguoiDung INT UNIQUE REFERENCES NGUOIDUNG
);

CREATE TABLE SACH
(
    id INT IDENTITY PRIMARY KEY,
    MaSach AS ('S'+RIGHT('00000'+CAST(id AS VARCHAR),5)) PERSISTED,
    idTuaSach INT REFERENCES TUASACH,
    SoLuong INT CHECK(SoLuong>=0),
    SoLuongConLai INT CHECK(SoLuongConLai>=0),
    DonGia INT,
    NamXB INT,
    NhaXB NVARCHAR(100)
);

CREATE TABLE CUONSACH
(
    id INT IDENTITY PRIMARY KEY,
    MaCuonSach AS ('CS'+RIGHT('0000'+CAST(id AS VARCHAR),4)) PERSISTED,
    idSach INT REFERENCES SACH,
    TinhTrang INT CHECK(TinhTrang IN (0,1))
);

CREATE TABLE PHIEUMUONTRA
(
    SoPhieuMuonTra INT IDENTITY PRIMARY KEY,
    idDocGia INT REFERENCES DOCGIA,
    idCuonSach INT REFERENCES CUONSACH,
    NgayMuon DATETIME,
    NgayTra DATETIME NULL,
    HanTra DATETIME,
    SoTienPhat INT DEFAULT 0,
    CONSTRAINT CK_NGAY CHECK(NgayTra IS NULL OR NgayTra >= NgayMuon)
);

CREATE TABLE PHIEUTHU
(
    SoPhieuThu INT IDENTITY PRIMARY KEY,
    idDocGia INT REFERENCES DOCGIA,
    SoTienThu INT,
    NgayLap DATETIME
);

CREATE TABLE LICHSUNHAPSACH (
    id INT IDENTITY PRIMARY KEY,
    idSach INT,
    SoLuong INT,
    NgayNhap DATETIME DEFAULT GETDATE()
)

CREATE TABLE THAMSO (
    TuoiToiThieu INT,
    TuoiToiDa INT,
    SoSachMuonToiDa INT,
    SoNgayMuonToiDa INT,
    SoNgayGiaHan INT,
    SoLanGiaHanToiDa INT,
    TienPhatMoiNgay INT,
    TrangThai BIT
)
GO
-- RESET FORMAT
SET DATEFORMAT DMY
GO

-------------------------------
-- NHÓM NGƯỜI DÙNG
-------------------------------
INSERT INTO NHOMNGUOIDUNG VALUES (N'Quản Lý')
INSERT INTO NHOMNGUOIDUNG VALUES (N'Thủ Thư')
INSERT INTO NHOMNGUOIDUNG VALUES (N'Độc Giả')
GO

-------------------------------
-- CHỨC NĂNG
-------------------------------
INSERT INTO CHUCNANG VALUES ('QLDG', N'Quản Lý Độc Giả')
INSERT INTO CHUCNANG VALUES ('QLS', N'Quản Lý Sách')
INSERT INTO CHUCNANG VALUES ('QLPM', N'Quản Lý Mượn Trả')
INSERT INTO CHUCNANG VALUES ('QLPT', N'Quản Lý Phiếu Thu')
INSERT INTO CHUCNANG VALUES ('BCTK', N'Báo Cáo')
INSERT INTO CHUCNANG VALUES ('QLND', N'Quản Lý User')
INSERT INTO CHUCNANG VALUES ('TDQD', N'Quy Định')
INSERT INTO CHUCNANG VALUES ('DG', N'Độc Giả')
GO

-------------------------------
-- PHÂN QUYỀN
-------------------------------
INSERT INTO PHANQUYEN VALUES (1,6)
INSERT INTO PHANQUYEN VALUES (2,1),(2,2),(2,3),(2,4),(2,5),(2,7)
INSERT INTO PHANQUYEN VALUES (3,8)
GO

SET DATEFORMAT DMY
GO

-------------------------------
-- NGƯỜI DÙNG
-------------------------------

-- ADMIN
INSERT INTO NGUOIDUNG (TenNguoiDung, NgaySinh, ChucVu, TenDangNhap, MatKhau, idNhomNguoiDung)
VALUES (N'Phùng Tiến Đạt', '24/06/2004', N'Admin', 'admin', '123', 1)

-- THỦ THƯ
INSERT INTO NGUOIDUNG (TenNguoiDung, NgaySinh, ChucVu, TenDangNhap, MatKhau, idNhomNguoiDung)
VALUES (N'Thủ Thư', NULL, N'Thủ thư', 'lib', '123', 2)

-- 10 ĐỘC GIẢ
INSERT INTO NGUOIDUNG (TenNguoiDung, NgaySinh, TenDangNhap, MatKhau, idNhomNguoiDung)
VALUES 
(N'Nguyễn Văn A','01/01/2003','dg1','123',3),
(N'Nguyễn Văn B','02/01/2003','dg2','123',3),
(N'Nguyễn Văn C','03/01/2003','dg3','123',3),
(N'Nguyễn Văn D','04/01/2003','dg4','123',3),
(N'Nguyễn Văn E','05/01/2003','dg5','123',3),
(N'Nguyễn Văn F','06/01/2003','dg6','123',3),
(N'Nguyễn Văn G','07/01/2003','dg7','123',3),
(N'Nguyễn Văn H','08/01/2003','dg8','123',3),
(N'Nguyễn Văn I','09/01/2003','dg9','123',3),
(N'Nguyễn Văn K','10/01/2003','dg10','123',3)
GO

-------------------------------
-- LOẠI ĐỘC GIẢ
-------------------------------
INSERT INTO LOAIDOCGIA VALUES(N'Giảng viên')
INSERT INTO LOAIDOCGIA VALUES(N'Sinh viên')
GO

-------------------------------
-- ĐỘC GIẢ (ĐỦ CỘT)
-------------------------------
INSERT INTO DOCGIA 
(TenDocGia, NgaySinh, DiaChi, Email, SoDienThoai, NgayLapThe, NgayHetHan, idLoaiDocGia, idNguoiDung)
VALUES 
(N'Nguyễn Văn A','2003-01-01',N'HCM','a@gmail.com','0900000001','2024-01-01','2025-01-01',2,3),
(N'Nguyễn Văn B','2003-01-02',N'HCM','b@gmail.com','0900000002','2024-01-01','2025-01-01',2,4),
(N'Nguyễn Văn C','2003-01-03',N'HCM','c@gmail.com','0900000003','2024-01-01','2025-01-01',2,5),
(N'Nguyễn Văn D','2003-01-04',N'HCM','d@gmail.com','0900000004','2024-01-01','2025-01-01',2,6),
(N'Nguyễn Văn E','2003-01-05',N'HCM','e@gmail.com','0900000005','2024-01-01','2025-01-01',2,7),
(N'Nguyễn Văn F','2003-01-06',N'HCM','f@gmail.com','0900000006','2024-01-01','2025-01-01',1,8),
(N'Nguyễn Văn G','2003-01-07',N'HCM','g@gmail.com','0900000007','2024-01-01','2025-01-01',1,9),
(N'Nguyễn Văn H','2003-01-08',N'HCM','h@gmail.com','0900000008','2024-01-01','2025-01-01',1,10),
(N'Nguyễn Văn I','2003-01-09',N'HCM','i@gmail.com','0900000009','2024-01-01','2025-01-01',1,11),
(N'Nguyễn Văn K','2003-01-10',N'HCM','k@gmail.com','0900000010','2024-01-01','2025-01-01',1,12)
GO

-------------------------------
-- THỂ LOẠI (10)
-------------------------------
INSERT INTO THELOAI (TenTheLoai) VALUES
(N'CNTT'),
(N'Khoa học'),
(N'Giáo trình'),
(N'Tiểu thuyết'),
(N'Kinh tế'),
(N'Tâm lý'),
(N'Lịch sử'),
(N'Ngoại ngữ'),
(N'Kỹ năng'),
(N'Khác')
GO

-------------------------------
-- TỰA SÁCH (ĐÚNG CỘT)
-------------------------------
INSERT INTO TUASACH (TenTuaSach, idTheLoai) VALUES
(N'SQL Cơ Bản',1),
(N'AI Căn Bản',1),
(N'Data Mining',2),
(N'Lập Trình C#',1),
(N'Kinh Tế Vi Mô',5),
(N'Tâm Lý Học',6),
(N'Lịch Sử VN',7),
(N'Tiếng Anh Giao Tiếp',8),
(N'Kỹ Năng Mềm',9),
(N'Truyện Ngắn Hay',4)
GO

-------------------------------
-- THAM SỐ
-------------------------------
INSERT INTO THAMSO
(TuoiToiThieu, TuoiToiDa, SoSachMuonToiDa, SoNgayMuonToiDa, SoNgayGiaHan, SoLanGiaHanToiDa, TienPhatMoiNgay, TrangThai)
VALUES
(18, 55, 6, 8, 5, 4, 1000, 1)
GO
GO
-- ==========================================================
-- 2. INDEX (QUAN TRỌNG)
-- ==========================================================

CREATE INDEX IX_DOCGIA_Loai ON DOCGIA(idLoaiDocGia);
CREATE INDEX IX_SACH_TuaSach ON SACH(idTuaSach);
CREATE INDEX IX_PM_DocGia ON PHIEUMUONTRA(idDocGia);
CREATE INDEX IX_PM_CuonSach ON PHIEUMUONTRA(idCuonSach);
CREATE INDEX IX_CUONSACH_Sach ON CUONSACH(idSach);

-- ==========================================================
-- 3. VIEW
-- ==========================================================
GO
CREATE VIEW V_MUON_CHUATRA AS
SELECT DG.TenDocGia, TS.TenTuaSach, PM.NgayMuon, PM.HanTra
FROM PHIEUMUONTRA PM
JOIN DOCGIA DG ON PM.idDocGia = DG.id
JOIN CUONSACH CS ON PM.idCuonSach = CS.id
JOIN SACH S ON CS.idSach = S.id
JOIN TUASACH TS ON S.idTuaSach = TS.id
WHERE PM.NgayTra IS NULL;

-- ==========================================================
-- 4. TRIGGER (FIX MULTI ROW)
-- ==========================================================

GO
CREATE TRIGGER TRG_CUONSACH_AFTER
ON PHIEUMUONTRA
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- ===== 1. Xử lý MƯỢN (INSERT mới) =====
    UPDATE S
    SET SoLuongConLai = SoLuongConLai - T.SoLuong
    FROM SACH S
    JOIN (
        SELECT CS.idSach, COUNT(*) SoLuong
        FROM inserted i
        JOIN CUONSACH CS ON i.idCuonSach = CS.id
        WHERE i.NgayTra IS NULL  -- mới mượn
        GROUP BY CS.idSach
    ) T ON S.id = T.idSach;

    -- ===== 2. Xử lý TRẢ (UPDATE NgayTra) =====
    UPDATE S
    SET SoLuongConLai = SoLuongConLai + T.SoLuong
    FROM SACH S
    JOIN (
        SELECT CS.idSach, COUNT(*) SoLuong
        FROM inserted i
        JOIN CUONSACH CS ON i.idCuonSach = CS.id
        JOIN deleted d ON i.SoPhieuMuonTra = d.SoPhieuMuonTra
        WHERE i.NgayTra IS NOT NULL
          AND (d.NgayTra IS NULL OR d.NgayTra <> i.NgayTra)
        GROUP BY CS.idSach
    ) T ON S.id = T.idSach;

    -- ===== 3. Cập nhật trạng thái CUONSACH =====
    UPDATE CS
    SET TinhTrang = CASE WHEN i.NgayTra IS NULL THEN 0 ELSE 1 END
    FROM CUONSACH CS
    JOIN inserted i ON CS.id = i.idCuonSach;

END
GO

-- ==========================================================
-- 5. STORE PROCEDURE (CHUẨN HƠN)
-- ==========================================================

GO
CREATE PROC SP_MuonSach
    @idDocGia INT,
    @idCuonSach INT
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM PHIEUMUONTRA
        WHERE idCuonSach = @idCuonSach AND NgayTra IS NULL
    )
    BEGIN
        RAISERROR(N'Sách đã được mượn',16,1);
        RETURN;
    END

    INSERT INTO PHIEUMUONTRA(idDocGia,idCuonSach,NgayMuon,HanTra)
    VALUES(@idDocGia,@idCuonSach,GETDATE(),DATEADD(DAY,4,GETDATE()));
END
GO

CREATE PROC SP_TraSach
    @SoPhieu INT
AS
BEGIN
    DECLARE @HanTra DATETIME;

    SELECT @HanTra = HanTra
    FROM PHIEUMUONTRA
    WHERE SoPhieuMuonTra = @SoPhieu;

    UPDATE PHIEUMUONTRA
    SET NgayTra = GETDATE(),
        SoTienPhat =
        CASE
            WHEN GETDATE() > @HanTra
            THEN DATEDIFF(DAY,@HanTra,GETDATE()) * 1000
            ELSE 0
        END
    WHERE SoPhieuMuonTra = @SoPhieu;
END
GO
CREATE PROC SP_MuonSach_TuDong
    @idDocGia INT,
    @idTuaSach INT,
    @NgayMuon DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @idCuonSach INT;
    DECLARE @SoNgayMuon INT;

    -- Lấy tham số
    SELECT @SoNgayMuon = SoNgayMuonToiDa 
    FROM THAMSO WHERE TrangThai = 1;

    -- 🔥 Lấy 1 cuốn còn
    SELECT TOP 1 @idCuonSach = CS.id
    FROM CUONSACH CS
    JOIN SACH S ON CS.idSach = S.id
    WHERE S.idTuaSach = @idTuaSach
      AND CS.TinhTrang = 1;

	
    IF @idCuonSach IS NULL
    BEGIN
        RAISERROR(N'Hết sách!',16,1);
        RETURN;
    END

    -- Insert (trigger sẽ xử lý phần còn lại)
    INSERT INTO PHIEUMUONTRA(idDocGia,idCuonSach,NgayMuon,HanTra)
    VALUES(
        @idDocGia,
        @idCuonSach,
        @NgayMuon,
        DATEADD(DAY, @SoNgayMuon, @NgayMuon)
    );
END
GO


INSERT INTO SACH (idTuaSach, SoLuong, SoLuongConLai, DonGia, NamXB, NhaXB)
VALUES
(1, 5, 5, 50000, 2020, N'NXB Trẻ'),
(2, 5, 5, 60000, 2021, N'NXB Giáo Dục'),
(3, 5, 5, 70000, 2019, N'NXB Khoa Học'),
(4, 5, 5, 80000, 2022, N'NXB CNTT'),
(5, 5, 5, 90000, 2018, N'NXB Kinh Tế'),
(6, 5, 5, 55000, 2020, N'NXB Tâm Lý'),
(7, 5, 5, 65000, 2017, N'NXB Lịch Sử'),
(8, 5, 5, 75000, 2021, N'NXB Ngoại Ngữ'),
(9, 5, 5, 85000, 2022, N'NXB Kỹ Năng'),
(10,5, 5, 95000, 2016, N'NXB Văn Học');
GO

DECLARE @i INT = 1
WHILE @i <= 10
BEGIN
    INSERT INTO CUONSACH (idSach, TinhTrang) VALUES (@i, 1)
    INSERT INTO CUONSACH (idSach, TinhTrang) VALUES (@i, 1)
    INSERT INTO CUONSACH (idSach, TinhTrang) VALUES (@i, 1)
    INSERT INTO CUONSACH (idSach, TinhTrang) VALUES (@i, 1)
    INSERT INTO CUONSACH (idSach, TinhTrang) VALUES (@i, 1)
    SET @i = @i + 1
END
GO

INSERT INTO PHIEUMUONTRA (idDocGia, idCuonSach, NgayMuon, HanTra)
VALUES 
(1, 1, GETDATE()-2, GETDATE()+2),
(2, 2, GETDATE()-5, GETDATE()-1), -- quá hạn
(3, 3, GETDATE()-1, GETDATE()+3);

-- ĐÃ TRẢ
INSERT INTO PHIEUMUONTRA (idDocGia, idCuonSach, NgayMuon, HanTra, NgayTra, SoTienPhat)
VALUES 
(4, 4, GETDATE()-10, GETDATE()-5, GETDATE()-3, 2000),
(5, 5, GETDATE()-8, GETDATE()-4, GETDATE()-4, 0),
(6, 6, GETDATE()-6, GETDATE()-2, GETDATE()-1, 1000);
ALTER TABLE LICHSUNHAPSACH ADD DonGia DECIMAL(18,2)
GO
GO

GO
INSERT INTO PHIEUMUONTRA (idDocGia, idCuonSach, NgayMuon, HanTra)
VALUES 
(1, 10, GETDATE()-10, GETDATE()-5)
select * from CUONSACH

SELECT                     
    DG.MaDocGia,
    DG.TenDocGia,
    DG.TongNoHienTai
FROM DOCGIA DG
WHERE DG.TongNoHienTai > 0

ALTER TRIGGER TRG_CUONSACH_AFTER
ON PHIEUMUONTRA
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- ===== 1. MƯỢN =====
    UPDATE S
    SET SoLuongConLai = SoLuongConLai - T.SoLuong
    FROM SACH S
    JOIN (
        SELECT CS.idSach, COUNT(*) SoLuong
        FROM inserted i
        JOIN CUONSACH CS ON i.idCuonSach = CS.id
        WHERE i.NgayTra IS NULL
        GROUP BY CS.idSach
    ) T ON S.id = T.idSach;

    -- ===== 2. TRẢ =====
    DECLARE @TienPhatMoiNgay INT;
    SELECT @TienPhatMoiNgay = TienPhatMoiNgay 
    FROM THAMSO WHERE TrangThai = 1;

    -- 🔥 update tiền phạt
    UPDATE PM
    SET SoTienPhat =
        CASE 
            WHEN GETDATE() > PM.HanTra
            THEN DATEDIFF(DAY, PM.HanTra, GETDATE()) * @TienPhatMoiNgay
            ELSE 0
        END
    FROM PHIEUMUONTRA PM
    JOIN inserted i ON PM.SoPhieuMuonTra = i.SoPhieuMuonTra
    WHERE i.NgayTra IS NOT NULL;

    -- 🔥 cộng nợ độc giả
    UPDATE DG
    SET TongNoHienTai = DG.TongNoHienTai + T.TienPhat
    FROM DOCGIA DG
    JOIN (
        SELECT PM.idDocGia, PM.SoTienPhat AS TienPhat
        FROM PHIEUMUONTRA PM
        JOIN inserted i ON PM.SoPhieuMuonTra = i.SoPhieuMuonTra
        WHERE i.NgayTra IS NOT NULL
    ) T ON DG.id = T.idDocGia;

    -- ===== 3. cập nhật trạng thái cuốn sách =====
    UPDATE CS
    SET TinhTrang = CASE WHEN i.NgayTra IS NULL THEN 0 ELSE 1 END
    FROM CUONSACH CS
    JOIN inserted i ON CS.id = i.idCuonSach;

END

