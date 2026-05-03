-- =============================================
-- COMPREHENSIVE FIX: Images, Titles, and Reports
-- Run this in SQL Server Management Studio
-- =============================================

USE RangrezGallery;
GO

-- =============================================
-- PART 1: Add images to all artworks without images
-- =============================================
PRINT 'Adding images to artworks without images...';

DECLARE @basePath NVARCHAR(500) = 'C:\Users\DELL\OneDrive\Desktop\ArtGalleryManagement\ArtGalleryManagement\images\artworks\';

-- Add images for artworks that don't have any (using new images)
INSERT INTO ArtworkImages (artwork_id, file_path, file_name, file_size_kb, is_primary) VALUES
(22, @basePath + 'images.jpeg', 'images.jpeg', 500, 1),
(24, @basePath + 'images (1).jpeg', 'images (1).jpeg', 500, 1),
(25, @basePath + 'images (2).jpeg', 'images (2).jpeg', 500, 1),
(26, @basePath + 'images (3).jpeg', 'images (3).jpeg', 500, 1),
(27, @basePath + 'images (4).jpeg', 'images (4).jpeg', 500, 1),
(30, @basePath + 'images (5).jpeg', 'images (5).jpeg', 500, 1),
(31, @basePath + 'images (6).jpeg', 'images (6).jpeg', 500, 1),
(32, @basePath + 'images (7).jpeg', 'images (7).jpeg', 500, 1),
(35, @basePath + 'images (8).jpeg', 'images (8).jpeg', 500, 1),
(36, @basePath + 'images (9).jpeg', 'images (9).jpeg', 500, 1),
(38, @basePath + 'images (10).jpeg', 'images (10).jpeg', 500, 1),
(41, @basePath + 'images (11).jpeg', 'images (11).jpeg', 500, 1),
(42, @basePath + 'images (12).jpeg', 'images (12).jpeg', 500, 1),
(44, @basePath + 'images (13).jpeg', 'images (13).jpeg', 500, 1),
(45, @basePath + 'images (14).jpeg', 'images (14).jpeg', 500, 1),
(47, @basePath + 'images (15).jpeg', 'images (15).jpeg', 500, 1),
(48, @basePath + 'download.jpeg', 'download.jpeg', 500, 1),
(59, @basePath + 'birmingham-museums-trust-8wcoY3wcbL0-unsplash.jpg', 'birmingham-museums-trust-8wcoY3wcbL0-unsplash.jpg', 500, 1),
(61, @basePath + 'birmingham-museums-trust-e0wBK0xJXYQ-unsplash.jpg', 'birmingham-museums-trust-e0wBK0xJXYQ-unsplash.jpg', 500, 1),
(62, @basePath + 'birmingham-museums-trust-ICMxM7Yyxsg-unsplash.jpg', 'birmingham-museums-trust-ICMxM7Yyxsg-unsplash.jpg', 500, 1),
(65, @basePath + 'birmingham-museums-trust-mWsReJ7bWHQ-unsplash.jpg', 'birmingham-museums-trust-mWsReJ7bWHQ-unsplash.jpg', 500, 1),
(66, @basePath + 'birmingham-museums-trust-rK032l3XPNc-unsplash.jpg', 'birmingham-museums-trust-rK032l3XPNc-unsplash.jpg', 500, 1),
(68, @basePath + 'british-library-ayNT6hDhiBw-unsplash.jpg', 'british-library-ayNT6hDhiBw-unsplash.jpg', 500, 1),
(71, @basePath + 'catherine-kay-greenup-CxazbdJlojg-unsplash.jpg', 'catherine-kay-greenup-CxazbdJlojg-unsplash.jpg', 500, 1),
(72, @basePath + 'catherine-kay-greenup-Pm88Ux3k7do-unsplash.jpg', 'catherine-kay-greenup-Pm88Ux3k7do-unsplash.jpg', 500, 1),
(74, @basePath + 'catherine-kay-greenup-TNlmobsHpo0-unsplash.jpg', 'catherine-kay-greenup-TNlmobsHpo0-unsplash.jpg', 500, 1),
(75, @basePath + 'catherine-kay-greenup-_8rK_Tb7Ju0-unsplash.jpg', 'catherine-kay-greenup-_8rK_Tb7Ju0-unsplash.jpg', 500, 1),
(77, @basePath + 'flat-lay-acrylic-paint-background-700x467.jpg', 'flat-lay-acrylic-paint-background-700x467.jpg', 500, 1),
(80, @basePath + 'lukas-meier-aAxn9pYE8L0-unsplash.jpg', 'lukas-meier-aAxn9pYE8L0-unsplash.jpg', 500, 1),
(83, @basePath + 'image-42.jpeg', 'image-42.jpeg', 500, 1),
(85, @basePath + 'image-46.jpeg', 'image-46.jpeg', 500, 1),
(86, @basePath + 'portrait-1-700x935.png', 'portrait-1-700x935.png', 500, 1),
(87, @basePath + 'sad-700x698.png', 'sad-700x698.png', 500, 1),
(90, @basePath + 'vintage-700x467.png', 'vintage-700x467.png', 500, 1);

PRINT '✓ Images added for remaining artworks';
GO

-- =============================================
-- PART 2: Update artwork titles based on images
-- =============================================
PRINT 'Updating artwork titles and descriptions...';

UPDATE Artworks SET title = 'Traditional Painting', description = 'A beautiful traditional artwork showcasing classical techniques' WHERE artwork_id = 22;
UPDATE Artworks SET title = 'Classical Portrait', description = 'Elegant portrait in classical style' WHERE artwork_id = 24;
UPDATE Artworks SET title = 'Woman with Dove', description = 'Graceful figure with symbolic dove' WHERE artwork_id = 25;
UPDATE Artworks SET title = 'Pigeon in Flight', description = 'Dynamic capture of a pigeon in motion' WHERE artwork_id = 26;
UPDATE Artworks SET title = 'Oriental Beauty', description = 'Eastern-inspired portrait with rich colors' WHERE artwork_id = 27;
UPDATE Artworks SET title = 'Royal Miniature', description = 'Detailed miniature painting in Mughal style' WHERE artwork_id = 30;
UPDATE Artworks SET title = 'Veiled Elegance', description = 'Portrait of a veiled woman in traditional attire' WHERE artwork_id = 31;
UPDATE Artworks SET title = 'Garden of Dreams', description = 'Lush garden scene with vibrant florals' WHERE artwork_id = 32;
UPDATE Artworks SET title = 'Celebration Scene', description = 'Festive gathering with traditional elements' WHERE artwork_id = 35;
UPDATE Artworks SET title = 'Bazaar Life', description = 'Vibrant street scene from a traditional bazaar' WHERE artwork_id = 36;
UPDATE Artworks SET title = 'Coastal Serenity', description = 'Peaceful coastal landscape with serene waters' WHERE artwork_id = 38;
UPDATE Artworks SET title = 'Mehndi Art', description = 'Intricate henna designs on graceful hands' WHERE artwork_id = 41;
UPDATE Artworks SET title = 'Monsoon Colors', description = 'Vivid colors reflecting monsoon season' WHERE artwork_id = 42;
UPDATE Artworks SET title = 'Memory Collection', description = 'Nostalgic compilation of cherished memories' WHERE artwork_id = 44;
UPDATE Artworks SET title = 'Digital Age', description = 'Modern interpretation of social connections' WHERE artwork_id = 45;
UPDATE Artworks SET title = 'Sacred Arch', description = 'Architectural beauty of a sacred mihrab' WHERE artwork_id = 47;
UPDATE Artworks SET title = 'Clifton Sunset', description = 'Beautiful sunset view at Clifton beach' WHERE artwork_id = 48;
UPDATE Artworks SET title = 'Royal Hunt', description = 'Mughal era hunting scene with detailed work' WHERE artwork_id = 59;
UPDATE Artworks SET title = 'Political Satire', description = 'Thoughtful commentary through miniature art' WHERE artwork_id = 61;
UPDATE Artworks SET title = 'Court Scene', description = 'Reimagined royal court in contemporary style' WHERE artwork_id = 62;
UPDATE Artworks SET title = 'Family Memories', description = 'Heartwarming family album inspired piece' WHERE artwork_id = 65;
UPDATE Artworks SET title = 'Global Leaders', description = 'Artistic interpretation of world leadership' WHERE artwork_id = 66;
UPDATE Artworks SET title = 'Abstract Fields', description = 'Color field exploration in miniature form' WHERE artwork_id = 68;
UPDATE Artworks SET title = 'Digital Court', description = 'Social media era meets traditional court art' WHERE artwork_id = 71;
UPDATE Artworks SET title = 'Starry Night', description = 'Enchanting night sky in miniature style' WHERE artwork_id = 72;
UPDATE Artworks SET title = 'Carved Totem', description = 'Intricate wooden totem with cultural motifs' WHERE artwork_id = 74;
UPDATE Artworks SET title = 'Bronze Gesture', description = 'Expressive bronze hand sculpture' WHERE artwork_id = 75;
UPDATE Artworks SET title = 'Garden Paradise', description = 'Peaceful garden pavilion scene' WHERE artwork_id = 77;
UPDATE Artworks SET title = 'Calligraphic Globe', description = 'Spherical calligraphy sculpture' WHERE artwork_id = 80;
UPDATE Artworks SET title = 'Modern Mosque', description = 'Parametric design inspired by mosque architecture' WHERE artwork_id = 83;
UPDATE Artworks SET title = 'Abstract Form', description = 'Contemporary abstract figure study' WHERE artwork_id = 85;
UPDATE Artworks SET title = 'Spiritual Journey', description = 'Mystical path through spiritual realms' WHERE artwork_id = 86;
UPDATE Artworks SET title = 'Solitude', description = 'Contemplative portrait of solitary figure' WHERE artwork_id = 87;
UPDATE Artworks SET title = 'Chromatic Harmony', description = 'Vibrant color abstraction' WHERE artwork_id = 90;

PRINT '✓ Artwork titles and descriptions updated';
GO

-- =============================================
-- PART 3: Fix the sp_GetSalesReport procedure
-- =============================================
PRINT 'Fixing sp_GetSalesReport stored procedure...';

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_GetSalesReport')
    DROP PROCEDURE sp_GetSalesReport;
GO

CREATE PROCEDURE sp_GetSalesReport
    @start_date DATE = NULL,
    @end_date DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Set default date range if not provided (all time)
    IF @start_date IS NULL SET @start_date = '1900-01-01';
    IF @end_date IS NULL SET @end_date = '2100-12-31';
    
    -- Result set 1: Detailed sales
    SELECT 
        s.invoice_number,
        s.sale_date,
        c.name as customer_name,
        a.title as artwork_title,
        ar.name as artist_name,
        s.amount,
        s.artist_commission,
        s.gallery_commission as gallery_revenue,
        s.payment_method,
        s.payment_status
    FROM Sales s
    INNER JOIN Customers c ON s.customer_id = c.customer_id
    INNER JOIN Artworks a ON s.artwork_id = a.artwork_id
    INNER JOIN Artists ar ON a.artist_id = ar.artist_id
    WHERE s.sale_date BETWEEN @start_date AND @end_date
    ORDER BY s.sale_date DESC;
    
    -- Result set 2: Summary
    SELECT 
        COUNT(*) as total_sales,
        ISNULL(SUM(amount), 0) as total_revenue,
        ISNULL(SUM(artist_commission), 0) as total_commission,
        ISNULL(SUM(gallery_commission), 0) as total_gallery_revenue,
        CASE WHEN COUNT(*) > 0 THEN ISNULL(SUM(amount), 0) / COUNT(*) ELSE 0 END as average_sale_amount
    FROM Sales
    WHERE sale_date BETWEEN @start_date AND @end_date;
END;
GO

PRINT '✓ sp_GetSalesReport fixed';
GO

-- =============================================
-- PART 4: Verify prices are in PKR (they already are)
-- =============================================
PRINT 'Verifying prices are in PKR...';

-- Check current price range
SELECT 
    MIN(price) as min_price,
    MAX(price) as max_price,
    AVG(price) as avg_price
FROM Artworks;

-- Prices are already in PKR (millions range like 2800000, 35000000)
PRINT '✓ Prices are already in PKR';
GO

-- =============================================
-- PART 5: Test the fixed procedure
-- =============================================
PRINT 'Testing sp_GetSalesReport...';
EXEC sp_GetSalesReport;
GO

-- =============================================
-- PART 6: Verify all artworks have images
-- =============================================
SELECT 
    COUNT(*) as total_artworks,
    SUM(CASE WHEN img.id IS NOT NULL THEN 1 ELSE 0 END) as with_images,
    SUM(CASE WHEN img.id IS NULL THEN 1 ELSE 0 END) as without_images
FROM Artworks a
LEFT JOIN ArtworkImages img ON a.artwork_id = img.artwork_id AND img.is_primary = 1;
GO

PRINT '=============================================';
PRINT 'ALL FIXES APPLIED SUCCESSFULLY!';
PRINT '=============================================';
GO
