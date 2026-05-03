-- Run this in SSMS to add Pakistani artworks if missing
USE RangrezGallery;
GO

-- Check if artworks exist
IF (SELECT COUNT(*) FROM Artworks) = 0
BEGIN
    PRINT 'Adding Pakistani artworks...';
    
    -- Insert Pakistani artworks (artist_id 1-10 should exist)
    INSERT INTO Artworks (title, inventory_code, artist_id, creation_date, medium, dimensions, price, status, location_id, description) VALUES
    ('Quran-e-Hakeem', 'INV-SAQ-001', 1, '1960-01-01', 'Calligraphy on Canvas', '120x180 cm', 25000000, 'Available', 1, 'Masterpiece of Islamic calligraphy by Sadequain'),
    ('Muraqqa-e-Chughtai', 'INV-CHU-001', 2, '1945-01-01', 'Watercolor', '60x90 cm', 18000000, 'Available', 1, 'Classic Mughal style painting by Chughtai'),
    ('Cosmic Abstraction', 'INV-GUL-001', 3, '1975-01-01', 'Oil on Canvas', '150x200 cm', 28000000, 'Available', 2, 'Abstract cosmic vision by Ismail Gulgee'),
    ('Village Life', 'INV-SAR-001', 4, '1980-01-01', 'Oil on Canvas', '100x150 cm', 8000000, 'Available', 2, 'Rural Pakistan scene by Anna Molka Ahmed'),
    ('Sufi Devotion', 'INV-SHA-001', 5, '1955-01-01', 'Oil on Canvas', '90x120 cm', 22000000, 'Available', 3, 'Spiritual masterpiece by Shakir Ali'),
    ('Lahore Fort', 'INV-AHM-001', 6, '1988-01-01', 'Acrylic on Canvas', '80x100 cm', 5000000, 'Available', 3, 'Historic Lahore architecture'),
    ('Truck Art Paradise', 'INV-TRK-001', 7, '2010-01-01', 'Mixed Media', '60x80 cm', 1500000, 'Available', 4, 'Traditional Pakistani truck art'),
    ('Indus Valley', 'INV-IND-001', 8, '2015-01-01', 'Watercolor', '50x70 cm', 2000000, 'Available', 4, 'Ancient Indus civilization inspired'),
    ('Karachi Sunset', 'INV-KAR-001', 9, '2020-01-01', 'Oil on Canvas', '100x80 cm', 3500000, 'Available', 5, 'Coastal beauty of Karachi'),
    ('Hunza Dreams', 'INV-HUN-001', 10, '2018-01-01', 'Acrylic', '90x60 cm', 2800000, 'Available', 5, 'Mountain landscape of Northern Pakistan');
    
    PRINT 'Added 10 Pakistani artworks successfully!';
END
ELSE
BEGIN
    PRINT 'Artworks already exist. Count: ' + CAST((SELECT COUNT(*) FROM Artworks) AS VARCHAR);
END
GO

-- Show artwork count
SELECT COUNT(*) as TotalArtworks FROM Artworks;
GO
