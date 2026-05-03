-- Insert your actual image files into the database
USE RangrezGallery;
GO

-- Base path for images
DECLARE @basePath NVARCHAR(500) = 'C:\Users\DELL\OneDrive\Desktop\ArtGalleryManagement\ArtGalleryManagement\images\artworks\';

-- Insert images for first 25 artworks (one image per artwork)
INSERT INTO ArtworkImages (artwork_id, file_path, file_name, file_size_kb, is_primary) VALUES
(1, @basePath + 'birmingham-museums-trust-8wcoY3wcbL0-unsplash.jpg', 'birmingham-museums-trust-8wcoY3wcbL0-unsplash.jpg', 500, 1),
(2, @basePath + 'birmingham-museums-trust-e0wBK0xJXYQ-unsplash.jpg', 'birmingham-museums-trust-e0wBK0xJXYQ-unsplash.jpg', 500, 1),
(3, @basePath + 'birmingham-museums-trust-ICMxM7Yyxsg-unsplash.jpg', 'birmingham-museums-trust-ICMxM7Yyxsg-unsplash.jpg', 500, 1),
(4, @basePath + 'birmingham-museums-trust-mWsReJ7bWHQ-unsplash.jpg', 'birmingham-museums-trust-mWsReJ7bWHQ-unsplash.jpg', 500, 1),
(5, @basePath + 'birmingham-museums-trust-rK032l3XPNc-unsplash.jpg', 'birmingham-museums-trust-rK032l3XPNc-unsplash.jpg', 500, 1),
(6, @basePath + 'british-library-ayNT6hDhiBw-unsplash.jpg', 'british-library-ayNT6hDhiBw-unsplash.jpg', 500, 1),
(7, @basePath + 'catherine-kay-greenup-CxazbdJlojg-unsplash.jpg', 'catherine-kay-greenup-CxazbdJlojg-unsplash.jpg', 500, 1),
(8, @basePath + 'catherine-kay-greenup-Pm88Ux3k7do-unsplash.jpg', 'catherine-kay-greenup-Pm88Ux3k7do-unsplash.jpg', 500, 1),
(9, @basePath + 'catherine-kay-greenup-TNlmobsHpo0-unsplash.jpg', 'catherine-kay-greenup-TNlmobsHpo0-unsplash.jpg', 500, 1),
(10, @basePath + 'catherine-kay-greenup-_8rK_Tb7Ju0-unsplash.jpg', 'catherine-kay-greenup-_8rK_Tb7Ju0-unsplash.jpg', 500, 1),
(11, @basePath + 'flat-lay-acrylic-paint-background-700x467.jpg', 'flat-lay-acrylic-paint-background-700x467.jpg', 500, 1),
(12, @basePath + 'lukas-meier-aAxn9pYE8L0-unsplash.jpg', 'lukas-meier-aAxn9pYE8L0-unsplash.jpg', 500, 1),
(13, @basePath + 'image-42.jpeg', 'image-42.jpeg', 500, 1),
(14, @basePath + 'image-46.jpeg', 'image-46.jpeg', 500, 1),
(15, @basePath + 'portrait-1-700x935.png', 'portrait-1-700x935.png', 500, 1),
(16, @basePath + 'sad-700x698.png', 'sad-700x698.png', 500, 1),
(17, @basePath + 'summer-flowers-painting-700x465.jpeg', 'summer-flowers-painting-700x465.jpeg', 500, 1),
(18, @basePath + 'vintage-700x467.png', 'vintage-700x467.png', 500, 1),
(19, @basePath + 'floral-pattern-with-butterfly-it-700x467.jpeg', 'floral-pattern-with-butterfly-it-700x467.jpeg', 500, 1),
(20, @basePath + 'orange-paint-textured-background-abstract-hand-made-700x467.jpg', 'orange-paint-textured-background-abstract-hand-made-700x467.jpg', 500, 1);

PRINT 'Inserted 20 artwork images successfully!';
GO

-- Verify insertion
SELECT ai.artwork_id, a.title, ai.file_name, ai.is_primary
FROM ArtworkImages ai
JOIN Artworks a ON ai.artwork_id = a.artwork_id
ORDER BY ai.artwork_id;
GO
