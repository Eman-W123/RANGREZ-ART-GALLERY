-- Fix sp_RecordSale with proper SET options
-- Run this in SQL Server Management Studio

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_RecordSale')
    DROP PROCEDURE sp_RecordSale;
GO

CREATE PROCEDURE sp_RecordSale
    @artwork_id INT,
    @customer_id INT,
    @amount DECIMAL(12,2),
    @payment_method NVARCHAR(50),
    @payment_status NVARCHAR(50) = 'Completed',
    @invoice_number NVARCHAR(100),
    @notes NVARCHAR(MAX) = NULL,
    @created_by NVARCHAR(100) = 'System',
    @new_sale_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET QUOTED_IDENTIFIER ON;
    SET ANSI_NULLS ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Validate artwork exists and is available
        DECLARE @artwork_status NVARCHAR(50);
        DECLARE @artist_id INT;
        DECLARE @commission_rate DECIMAL(5,2);

        SELECT @artwork_status = status, @artist_id = artist_id
        FROM Artworks WHERE artwork_id = @artwork_id;

        IF @artwork_status IS NULL
        BEGIN
            RAISERROR('Artwork not found', 16, 1);
            RETURN;
        END

        IF @artwork_status <> 'Available'
        BEGIN
            RAISERROR('Artwork is not available for sale', 16, 1);
            RETURN;
        END

        -- Check if customer exists
        IF NOT EXISTS (SELECT 1 FROM Customers WHERE customer_id = @customer_id AND is_active = 1)
        BEGIN
            RAISERROR('Customer not found or inactive', 16, 1);
            RETURN;
        END

        -- Get artist commission rate
        SELECT @commission_rate = ISNULL(commission_rate, 35.0) FROM Artists WHERE artist_id = @artist_id;

        -- Calculate artist commission
        DECLARE @artist_commission DECIMAL(12,2);
        SET @artist_commission = @amount * (@commission_rate / 100.0);

        -- Check if invoice number is unique
        IF EXISTS (SELECT 1 FROM Sales WHERE invoice_number = @invoice_number)
        BEGIN
            RAISERROR('Invoice number already exists', 16, 1);
            RETURN;
        END

        -- Insert sale (gallery_revenue is computed automatically)
        INSERT INTO Sales (artwork_id, customer_id, sale_date, amount, artist_commission,
                         payment_method, payment_status, invoice_number, notes, created_by)
        VALUES (@artwork_id, @customer_id, GETDATE(), @amount, @artist_commission,
                @payment_method, @payment_status, @invoice_number, @notes, ISNULL(@created_by, 'System'));

        SET @new_sale_id = SCOPE_IDENTITY();

        -- Update artwork status to Sold
        UPDATE Artworks SET status = 'Sold', updated_at = GETDATE() WHERE artwork_id = @artwork_id;

        -- Log action (only if we have a valid sale_id)
        IF @new_sale_id IS NOT NULL AND @new_sale_id > 0
        BEGIN
            INSERT INTO AuditLog (table_name, record_id, action, new_value, changed_by, changed_at)
            VALUES ('Sales', @new_sale_id, 'INSERT',
                    'Sale recorded: Invoice ' + @invoice_number + ', Amount: ' + CAST(@amount AS NVARCHAR(20)),
                    ISNULL(@created_by, 'System'), GETDATE());
        END

        -- Update customer statistics
        UPDATE Customers SET total_purchases = total_purchases + @amount WHERE customer_id = @customer_id;

        COMMIT TRANSACTION;
        PRINT 'Sale recorded successfully';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;
GO

PRINT 'sp_RecordSale created successfully with proper SET options';
GO
