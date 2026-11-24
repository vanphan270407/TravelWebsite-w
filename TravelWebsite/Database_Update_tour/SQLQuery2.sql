USE TravelWebsite;
GO

-- 1. Xóa sạch dữ liệu cũ của cả 3 bảng theo đúng thứ tự khóa ngoại và Reset ID về 1
DELETE FROM dbo.TourImage;
DELETE FROM dbo.Tour;
DELETE FROM dbo.Category;

DBCC CHECKIDENT ('dbo.TourImage', RESEED, 0);
DBCC CHECKIDENT ('dbo.Tour', RESEED, 0);
DBCC CHECKIDENT ('dbo.Category', RESEED, 0);
GO

-- 2. Chèn 9 danh mục (CategoryId = 1 -> 9)
INSERT INTO dbo.Category (Name) VALUES
(N'Miền Bắc - Núi'),        -- 1
(N'Miền Bắc - Biển'),       -- 2
(N'Miền Bắc - Đồng bằng'),  -- 3
(N'Miền Trung - Núi'),      -- 4
(N'Miền Trung - Biển'),     -- 5
(N'Miền Trung - Đồng bằng'),-- 6
(N'Miền Nam - Núi'),        -- 7
(N'Miền Nam - Biển'),       -- 8
(N'Miền Nam - Đồng bằng');  -- 9
GO

-- 3. Chèn 23 tour kèm ngày & đêm
INSERT INTO dbo.Tour (CategoryId, TourName, Price, Description, DurationDays, DurationNights) VALUES
(1, N'Tour Hà Giang - Cao nguyên đá Đồng Văn', 3500000, N'Khám phá cao nguyên đá Đồng Văn, đèo Mã Pí Lèng và cột cờ Lũng Cú.', 3, 2),
(1, N'Tour Mộc Châu - Săn mây và đồi chè trái tim', 2200000, N'Tham quan đồi chè trái tim, thác Dải Yếm và rừng thông Bản Áng.', 2, 1),
(1, N'Tour Sa Pa - Chinh phục đỉnh Fansipan', 3200000, N'Trải nghiệm cáp treo Fansipan, bản Cát Cát và núi Hàm Rồng.', 3, 2),

(2, N'Tour Đảo Cát Bà - Vịnh Lan Hạ', 2900000, N'Chèo kayak vịnh Lan Hạ, tắm biển Cát Cò và tham quan vườn quốc gia Cát Bà.', 3, 2),
(2, N'Tour Vịnh Hạ Long - Du thuyền ngủ đêm', 3800000, N'Tham quan hang Sửng Sốt, đảo Ti Tốp và ngắm hoàng hôn trên vịnh Hạ Long.', 2, 1),
(2, N'Tour Biển Sầm Sơn - Thanh Hóa', 2100000, N'Nghỉ dưỡng bãi biển Sầm Sơn, hòn Trống Mái và đền Độc Cước.', 3, 2),

(3, N'Tour Bắc Ninh - Về miền quan họ', 1500000, N'Tham quan chùa Dâu, đền Đô và thưởng thức dân ca quan họ Bắc Ninh.', 2, 1),
(3, N'Tour Hà Nội - Phố cổ và di sản ngàn năm', 2400000, N'Tham quan Văn Miếu Quốc Tử Giám, Hồ Gươm, Lăng Bác và phố cổ Hà Nội.', 2, 1),
(3, N'Tour Ninh Bình - Tràng An Bái Đính', 2600000, N'Ngồi thuyền khám phá quần thể danh thắng Tràng An, chùa Bái Đính và Hang Múa.', 2, 1),

(4, N'Tour Đà Lạt - Thành phố ngàn hoa', 3100000, N'Check-in Quảng trường Lâm Viên, đồi chè Cầu Đất và thung lũng Tình Yêu.', 3, 2),
(4, N'Tour Đà Nẵng - Bà Nà Hills Cầu Vàng', 3600000, N'Trải nghiệm cáp treo Bà Nà Hills, check-in Cầu Vàng và làng Pháp.', 3, 2),
(4, N'Tour Kon Tum - Măng Đen đại ngàn', 2950000, N'Tham quan Nhà thờ Gỗ Kon Tum, thác Pa Sỹ và rừng thông Măng Đen.', 3, 2),

(5, N'Tour Biển Nha Trang - Hòn Mun Hòn Tằm', 3700000, N'Lặn ngắm san hô tại Hòn Mun, tắm bùn khoáng và vui chơi tại VinWonders.', 3, 2),
(5, N'Tour Biển Phan Thiết - Mũi Né đồi cát bay', 2500000, N'Ngắm bình minh đồi cát bay, Suối Tiên và làng chài Mũi Né.', 3, 2),
(5, N'Tour Biển Mỹ An & Non Nước - Đà Nẵng', 3300000, N'Nghỉ dưỡng bãi biển Mỹ An, bãi biển Non Nước và danh thắng Ngũ Hành Sơn.', 3, 2),

(6, N'Tour Cố Đô Huế - Đại Nội và sông Hương', 2800000, N'Tham quan Đại Nội Huế, chùa Thiên Mụ, lăng Tự Đức và nghe ca Huế sông Hương.', 3, 2),

(7, N'Tour Núi Bà Đen - Tây Ninh', 1400000, N'Đi cáp treo lên đỉnh núi Bà Đen, viếng chùa Bà và tham quan Tòa Thánh Tây Ninh.', 2, 1),
(7, N'Tour Núi Thị Vải - Bà Rịa Vũng Tàu', 1200000, N'Chinh phục bậc thang đá núi Thị Vải, vãn cảnh chùa Linh Sơn Bửu Thiền.', 2, 1),

(8, N'Tour Côn Đảo - Biển xanh và di tích lịch sử', 5200000, N'Tắm biển bãi Đầm Trầu, viếng nghĩa trang Hàng Dương và khám phá Côn Đảo.', 3, 2),
(8, N'Tour Đảo Ngọc Phú Quốc - Nam Đảo', 4800000, N'Check-in Thị trấn Hoàng Hôn, cáp treo Hòn Thơm và tắm biển Bãi Sao.', 3, 2),
(8, N'Tour Biển Vũng Tàu - Bãi Sau Tượng Chúa', 1800000, N'Tắm biển Bãi Sau, leo tượng Chúa Kitô và thưởng thức hải sản Vũng Tàu.', 2, 1),

(9, N'Tour Cần Thơ - Chợ nổi Cái Răng', 1900000, N'Trải nghiệm chợ nổi Cái Răng buổi sáng, vườn trái cây và bến Ninh Kiều.', 2, 1),
(9, N'Tour Đồng Tháp - Làng hoa Sa Đéc & Tràm Chim', 1850000, N'Tham quan làng hoa Sa Đéc, nhà cổ Huỳnh Thủy Lê và vườn quốc gia Tràm Chim.', 2, 1);
GO

-- 4. Chèn 47 ảnh khớp 100% đuôi file thực tế (.webp, .png, .jpeg, .jpg)
INSERT INTO dbo.TourImage (TourId, ImagePath)
SELECT t.TourId, ImgData.ImagePath
FROM (VALUES
    (N'Tour Hà Giang - Cao nguyên đá Đồng Văn', '/Content/Images/HaGiang1.webp'),
    (N'Tour Hà Giang - Cao nguyên đá Đồng Văn', '/Content/Images/ha-giang-2.jpg'),
    (N'Tour Mộc Châu - Săn mây và đồi chè trái tim', '/Content/Images/MOCCHAU1.webp'),
    (N'Tour Mộc Châu - Săn mây và đồi chè trái tim', '/Content/Images/MOCCHAU2.jpg'),
    (N'Tour Sa Pa - Chinh phục đỉnh Fansipan', '/Content/Images/SAPA1.webp'),
    (N'Tour Sa Pa - Chinh phục đỉnh Fansipan', '/Content/Images/SAPA2.jpg'),
    (N'Tour Sa Pa - Chinh phục đỉnh Fansipan', '/Content/Images/SAPA3.jpg'),

    (N'Tour Đảo Cát Bà - Vịnh Lan Hạ', '/Content/Images/cat-ba1.jpg'),
    (N'Tour Đảo Cát Bà - Vịnh Lan Hạ', '/Content/Images/cat-ba2.jpg'),
    (N'Tour Vịnh Hạ Long - Du thuyền ngủ đêm', '/Content/Images/HALONG1.jpg'),
    (N'Tour Vịnh Hạ Long - Du thuyền ngủ đêm', '/Content/Images/HALONG2.jpg'),
    (N'Tour Biển Sầm Sơn - Thanh Hóa', '/Content/Images/SAMSON1.png'),
    (N'Tour Biển Sầm Sơn - Thanh Hóa', '/Content/Images/SAMSON2.jpeg'),

    (N'Tour Bắc Ninh - Về miền quan họ', '/Content/Images/BACNINH1.webp'),
    (N'Tour Bắc Ninh - Về miền quan họ', '/Content/Images/bacninh2.webp'),
    (N'Tour Hà Nội - Phố cổ và di sản ngàn năm', '/Content/Images/Hanoi1.jpg'),
    (N'Tour Hà Nội - Phố cổ và di sản ngàn năm', '/Content/Images/Hanoi2.jpg'),
    (N'Tour Ninh Bình - Tràng An Bái Đính', '/Content/Images/NinhBinh1.webp'),
    (N'Tour Ninh Bình - Tràng An Bái Đính', '/Content/Images/NinhBinh2.jpg'),

    (N'Tour Đà Lạt - Thành phố ngàn hoa', '/Content/Images/DaLat1.webp'),
    (N'Tour Đà Lạt - Thành phố ngàn hoa', '/Content/Images/Dalat2.png'),
    (N'Tour Đà Nẵng - Bà Nà Hills Cầu Vàng', '/Content/Images/DANAG1.jpg'),
    (N'Tour Đà Nẵng - Bà Nà Hills Cầu Vàng', '/Content/Images/DANAG2.jpg'),
    (N'Tour Kon Tum - Măng Đen đại ngàn', '/Content/Images/KonTum1.jpg'),
    (N'Tour Kon Tum - Măng Đen đại ngàn', '/Content/Images/KONTUM2.jpg'),

    (N'Tour Biển Nha Trang - Hòn Mun Hòn Tằm', '/Content/Images/Bien_NhaTrang1.jpg'),
    (N'Tour Biển Nha Trang - Hòn Mun Hòn Tằm', '/Content/Images/Bien_NhaTrang2.jpg'),
    (N'Tour Biển Phan Thiết - Mũi Né đồi cát bay', '/Content/Images/Bien_PhanThiet1.jpg'),
    (N'Tour Biển Phan Thiết - Mũi Né đồi cát bay', '/Content/Images/Bien_PhanThiet2.jpg'),
    (N'Tour Biển Mỹ An & Non Nước - Đà Nẵng', '/Content/Images/BienMyAn_DN.jpg'),
    (N'Tour Biển Mỹ An & Non Nước - Đà Nẵng', '/Content/Images/BienNonNuoc_DN.jpg'),

    (N'Tour Cố Đô Huế - Đại Nội và sông Hương', '/Content/Images/Hue1.jpg'),
    (N'Tour Cố Đô Huế - Đại Nội và sông Hương', '/Content/Images/hue2.jpg'),

    (N'Tour Núi Bà Đen - Tây Ninh', '/Content/Images/Nui_BaDen.webp'),
    (N'Tour Núi Bà Đen - Tây Ninh', '/Content/Images/Nui_Baden2.jpg'),
    (N'Tour Núi Thị Vải - Bà Rịa Vũng Tàu', '/Content/Images/Nui_ThiVai.jpg'),
    (N'Tour Núi Thị Vải - Bà Rịa Vũng Tàu', '/Content/Images/Nui_ThiVai1.webp'),

    (N'Tour Côn Đảo - Biển xanh và di tích lịch sử', '/Content/Images/ConDao1.jpg'),
    (N'Tour Côn Đảo - Biển xanh và di tích lịch sử', '/Content/Images/ConDao2.jpeg'),
    (N'Tour Đảo Ngọc Phú Quốc - Nam Đảo', '/Content/Images/PhuQuoc1.png'),
    (N'Tour Đảo Ngọc Phú Quốc - Nam Đảo', '/Content/Images/PhuQuoc2.jpg'),
    (N'Tour Biển Vũng Tàu - Bãi Sau Tượng Chúa', '/Content/Images/VTau1.webp'),
    (N'Tour Biển Vũng Tàu - Bãi Sau Tượng Chúa', '/Content/Images/VTau2.jpg'),

    (N'Tour Cần Thơ - Chợ nổi Cái Răng', '/Content/Images/CanTho1.webp'),
    (N'Tour Cần Thơ - Chợ nổi Cái Răng', '/Content/Images/CanTho2.jpg'),
    (N'Tour Đồng Tháp - Làng hoa Sa Đéc & Tràm Chim', '/Content/Images/DongThap.jpg'),
    (N'Tour Đồng Tháp - Làng hoa Sa Đéc & Tràm Chim', '/Content/Images/DongThap1.jpg')
) AS ImgData(TourName, ImagePath)
JOIN dbo.Tour t ON t.TourName = ImgData.TourName;
GO

-- 5. Kiểm tra kết quả ngay lập tức (Phải ra đủ 47 dòng và đuôi .webp/.png/.jpg đúng)
SELECT ti.ImageId, t.TourId, t.TourName, ti.ImagePath
FROM dbo.TourImage ti
JOIN dbo.Tour t ON ti.TourId = t.TourId
ORDER BY ti.ImageId;