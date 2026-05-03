-- =============================================
-- FIX: Add missing stored procedures
-- Run this script in SQL Server Management Studio
-- Database: RangrezGallery
-- =============================================

USE RangrezGallery;
GO

-- =============================================
-- FIX 1: Create sp_GetAllCustomers (Missing!)
-- This procedure was being called but didn't exist
-- =============================================
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_GetAllCustomers')
    DROP PROCEDURE sp_GetAllCustomers;
GO

CREATE PROCEDURE sp_GetAllCustomers
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c.customer_id,
        c.name,
        c.email,
        c.phone,
        c.address,
        c.city,
        c.country,
        c.customer_type,
        c.preferred_contact,
        c.registration_date,
        c.is_active,
        ISNULL(COUNT(s.sale_id), 0) AS total_purchases,
        ISNULL(SUM(s.amount), 0) AS total_spent
    FROM Customers c
    LEFT JOIN Sales s ON c.customer_id = s.customer_id
    WHERE c.is_active = 1
    GROUP BY 
        c.customer_id,
        c.name,
        c.email,
        c.phone,
        c.address,
        c.city,
        c.country,
        c.customer_type,
        c.preferred_contact,
        c.registration_date,
        c.is_active
    ORDER BY c.name;
END;
GO

PRINT '✓ sp_GetAllCustomers created successfully!';
GO

-- =============================================
-- FIX 2: Create sp_DeleteCustomer (Missing!)
-- =============================================
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_DeleteCustomer')
    DROP PROCEDURE sp_DeleteCustomer;
GO

CREATE PROCEDURE sp_DeleteCustomer
    @customer_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Soft delete - mark as inactive
    UPDATE Customers
    SET is_active = 0
    WHERE customer_id = @customer_id;
    
    IF @@ROWCOUNT = 0
        THROW 50001, 'Customer not found', 1;
        
    PRINT 'Customer deleted successfully';
END;
GO

PRINT '✓ sp_DeleteCustomer created successfully!';
GO

-- =============================================
-- FIX 3: Create sp_UpdateSale (Missing!)
-- For updating sale payment status and notes
-- =============================================
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_UpdateSale')
    DROP PROCEDURE sp_UpdateSale;
GO

CREATE PROCEDURE sp_UpdateSale
    @sale_id INT,
    @payment_status NVARCHAR(50),
    @payment_method NVARCHAR(50) = NULL,
    @notes NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Sales
    SET payment_status = @payment_status,
        payment_method = ISNULL(@payment_method, payment_method),
        notes = ISNULL(@notes, notes)
    WHERE sale_id = @sale_id;
    
    IF @@ROWCOUNT = 0
        THROW 50002, 'Sale not found', 1;
        
    PRINT 'Sale updated successfully';
END;
GO

PRINT '✓ sp_UpdateSale created successfully!';
GO

-- =============================================
-- FIX 4: Create sp_DeleteSale (Missing!)
-- Deletes sale and restores artwork to Available
-- =============================================
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_DeleteSale')
    DROP PROCEDURE sp_DeleteSale;
GO

CREATE PROCEDURE sp_DeleteSale
    @sale_id INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    
    -- Get artwork_id before deleting
    DECLARE @artwork_id INT;
    SELECT @artwork_id = artwork_id FROM Sales WHERE sale_id = @sale_id;
    
    IF @artwork_id IS NULL
    BEGIN
        ROLLBACK;
        THROW 50003, 'Sale not found', 1;
    END
    
    -- Delete the sale
    DELETE FROM Sales WHERE sale_id = @sale_id;
    
    -- Restore artwork status to Available
    UPDATE Artworks SET status = 'Available' WHERE artwork_id = @artwork_id;
    
    COMMIT;
    PRINT 'Sale deleted and artwork restored to Available';
END;
GO

PRINT '✓ sp_DeleteSale created successfully!';
GO

-- =============================================
-- Verify the procedures exist
-- =============================================
SELECT name, create_date 
FROM sys.procedures 
WHERE name IN ('sp_GetAllCustomers', 'sp_DeleteCustomer')
ORDER BY name;
GO

PRINT '';
PRINT '=========================================';
PRINT 'All missing procedures have been created!';
PRINT 'Your application should now work correctly.';
PRINT '=========================================';
