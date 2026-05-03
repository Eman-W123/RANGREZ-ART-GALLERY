-- =============================================
-- UPDATE IMAGE PATHS TO LOCAL FOLDER
-- Run this in SSMS on RangrezGallery database
-- =============================================

USE RangrezGallery;
GO

-- First, let's see what images are currently in the database
SELECT ai.*, a.title 
FROM ArtworkImages ai
JOIN Artworks a ON ai.artwork_id = a.artwork_id;
GO

-- Update all image paths to use the local images folder
-- Change 'C:\Users\DELL\OneDrive\Desktop\ArtGalleryManagement\ArtGalleryManagement\' 
-- to your actual project path if different

UPDATE ArtworkImages
SET file_path = 'C:\Users\DELL\OneDrive\Desktop\ArtGalleryManagement\ArtGalleryManagement\images\artworks\' + file_name;
GO

PRINT 'Image paths updated successfully!';
GO

-- View updated paths
SELECT ai.artwork_id, a.title, ai.file_path, ai.is_primary
FROM ArtworkImages ai
JOIN Artworks a ON ai.artwork_id = a.artwork_id
ORDER BY ai.artwork_id;
GO

-- =============================================
-- HOW TO ADD A NEW IMAGE FOR AN ARTWORK
-- =============================================
-- Step 1: Copy your image file to:
--   C:\Users\DELL\OneDrive\Desktop\ArtGalleryManagement\ArtGalleryManagement\images\artworks\
--
-- Step 2: Run this INSERT (change values as needed):
/*
INSERT INTO ArtworkImages (artwork_id, file_path, file_name, file_size_kb, is_primary)
VALUES (
    1,  -- artwork_id (run SELECT artwork_id, title FROM Artworks to find the ID)
    'C:\Users\DELL\OneDrive\Desktop\ArtGalleryManagement\ArtGalleryManagement\images\artworks\your_image.jpg',
    'your_image.jpg',
    500,  -- approximate file size in KB
    1     -- 1 = primary image (shown on card), 0 = additional image
);
*/

-- =============================================
-- ADD IMAGES FOR ALL ARTWORKS THAT DON'T HAVE ONE
-- =============================================
-- This shows artworks without images:
SELECT a.artwork_id, a.title, a.inventory_code
FROM Artworks a
LEFT JOIN ArtworkImages ai ON a.artwork_id = ai.artwork_id
WHERE ai.id IS NULL;
GO
