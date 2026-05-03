-- Add images to all Available artworks that don't have images
USE RangrezGallery;
GO

DECLARE @basePath NVARCHAR(500) = 'C:\Users\DELL\OneDrive\Desktop\ArtGalleryManagement\ArtGalleryManagement\images\artworks\';

-- Add images for artworks that don't have any
INSERT INTO ArtworkImages (artwork_id, file_path, file_name, file_size_kb, is_primary) VALUES
(21, @basePath + 'couple-hand-drawn-with-torn-paper-style-700x467.jpg', 'couple-hand-drawn-with-torn-paper-style-700x467.jpg', 500, 1),
(23, @basePath + 'floral-finger-painting-textured-wall-1-700x467.jpeg', 'floral-finger-painting-textured-wall-1-700x467.jpeg', 500, 1),
(28, @basePath + 'national-library-of-russia-LYAsv4hfOwE-unsplash.jpg', 'national-library-of-russia-LYAsv4hfOwE-unsplash.jpg', 500, 1),
(29, @basePath + 'purple-floral-wall-textured-background-1-700x467.jpg', 'purple-floral-wall-textured-background-1-700x467.jpg', 500, 1),
(33, @basePath + 'woman-traditional-oriental-clothes-walks-dense-forest-700x311.jpg', 'woman-traditional-oriental-clothes-walks-dense-forest-700x311.jpg', 500, 1),
(34, @basePath + 'birmingham-museums-trust-8wcoY3wcbL0-unsplash.jpg', 'birmingham-museums-trust-8wcoY3wcbL0-unsplash.jpg', 500, 1),
(37, @basePath + 'birmingham-museums-trust-e0wBK0xJXYQ-unsplash.jpg', 'birmingham-museums-trust-e0wBK0xJXYQ-unsplash.jpg', 500, 1),
(39, @basePath + 'birmingham-museums-trust-mWsReJ7bWHQ-unsplash.jpg', 'birmingham-museums-trust-mWsReJ7bWHQ-unsplash.jpg', 500, 1),
(40, @basePath + 'birmingham-museums-trust-rK032l3XPNc-unsplash.jpg', 'birmingham-museums-trust-rK032l3XPNc-unsplash.jpg', 500, 1),
(43, @basePath + 'british-library-ayNT6hDhiBw-unsplash.jpg', 'british-library-ayNT6hDhiBw-unsplash.jpg', 500, 1),
(46, @basePath + 'catherine-kay-greenup-CxazbdJlojg-unsplash.jpg', 'catherine-kay-greenup-CxazbdJlojg-unsplash.jpg', 500, 1),
(49, @basePath + 'catherine-kay-greenup-Pm88Ux3k7do-unsplash.jpg', 'catherine-kay-greenup-Pm88Ux3k7do-unsplash.jpg', 500, 1),
(60, @basePath + 'catherine-kay-greenup-TNlmobsHpo0-unsplash.jpg', 'catherine-kay-greenup-TNlmobsHpo0-unsplash.jpg', 500, 1),
(63, @basePath + 'catherine-kay-greenup-_8rK_Tb7Ju0-unsplash.jpg', 'catherine-kay-greenup-_8rK_Tb7Ju0-unsplash.jpg', 500, 1),
(64, @basePath + 'flat-lay-acrylic-paint-background-700x467.jpg', 'flat-lay-acrylic-paint-background-700x467.jpg', 500, 1),
(67, @basePath + 'floral-pattern-with-butterfly-it-700x467.jpeg', 'floral-pattern-with-butterfly-it-700x467.jpeg', 500, 1),
(69, @basePath + 'image-42.jpeg', 'image-42.jpeg', 500, 1),
(70, @basePath + 'image-46.jpeg', 'image-46.jpeg', 500, 1),
(73, @basePath + 'lukas-meier-aAxn9pYE8L0-unsplash.jpg', 'lukas-meier-aAxn9pYE8L0-unsplash.jpg', 500, 1),
(76, @basePath + 'orange-paint-textured-background-abstract-handmade-experimental-art-1-700x467.jpg', 'orange-paint-textured-background-abstract-handmade-experimental-art-1-700x467.jpg', 500, 1),
(78, @basePath + 'portrait-1-700x935.png', 'portrait-1-700x935.png', 500, 1),
(79, @basePath + 'sad-700x698.png', 'sad-700x698.png', 500, 1),
(81, @basePath + 'summer-flowers-painting-700x465.jpeg', 'summer-flowers-painting-700x465.jpeg', 500, 1),
(82, @basePath + 'vintage-700x467.png', 'vintage-700x467.png', 500, 1),
(84, @basePath + 'birmingham-museums-trust-ICMxM7Yyxsg-unsplash.jpg', 'birmingham-museums-trust-ICMxM7Yyxsg-unsplash.jpg', 500, 1),
(88, @basePath + 'couple-hand-drawn-with-torn-paper-style-700x467.jpg', 'couple-hand-drawn-with-torn-paper-style-700x467.jpg', 500, 1),
(89, @basePath + 'floral-finger-painting-textured-wall-1-700x467.jpeg', 'floral-finger-painting-textured-wall-1-700x467.jpeg', 500, 1),
(91, @basePath + 'national-library-of-russia-LYAsv4hfOwE-unsplash.jpg', 'national-library-of-russia-LYAsv4hfOwE-unsplash.jpg', 500, 1),
(92, @basePath + 'purple-floral-wall-textured-background-1-700x467.jpg', 'purple-floral-wall-textured-background-1-700x467.jpg', 500, 1),
(93, @basePath + 'woman-traditional-oriental-clothes-walks-dense-forest-700x311.jpg', 'woman-traditional-oriental-clothes-walks-dense-forest-700x311.jpg', 500, 1);

PRINT 'Added images for 30 more artworks!';
GO

-- Verify all Available artworks now have images
SELECT TOP 10 a.artwork_id, a.title, 
    CASE WHEN img.id IS NULL THEN 'NO IMAGE' ELSE 'HAS IMAGE' END as has_image
FROM Artworks a 
LEFT JOIN ArtworkImages img ON a.artwork_id = img.artwork_id AND img.is_primary = 1
WHERE a.status = 'Available'
ORDER BY a.title;
GO
