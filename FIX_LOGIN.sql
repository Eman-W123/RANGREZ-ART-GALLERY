-- FIX LOGIN ISSUE
-- Run this in SQL Server Management Studio on RangrezGallery database

USE RangrezGallery;
GO

-- First, let's check if the user was registered
SELECT * FROM Users;
GO

-- Drop and recreate sp_UserLogin with better debugging
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_UserLogin')
    DROP PROCEDURE sp_UserLogin;
GO

CREATE PROCEDURE sp_UserLogin
    @username NVARCHAR(100),
    @password_hash NVARCHAR(255),
    @login_successful BIT OUTPUT,
    @user_id INT OUTPUT,
    @user_role NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @login_successful = 0;
    SET @user_id = 0;
    SET @user_role = '';
    
    BEGIN TRY
        -- Check if user exists and credentials match
        IF EXISTS (
            SELECT 1 FROM Users 
            WHERE username = @username 
            AND password_hash = @password_hash 
            AND is_active = 1
        )
        BEGIN
            -- Get user details
            SELECT 
                @user_id = user_id,
                @user_role = role
            FROM Users
            WHERE username = @username AND password_hash = @password_hash;
            
            -- Update last login
            UPDATE Users
            SET last_login = GETDATE()
            WHERE user_id = @user_id;
            
            SET @login_successful = 1;
        END
    END TRY
    BEGIN CATCH
        SET @login_successful = 0;
    END CATCH
END;
GO

PRINT '✓ sp_UserLogin recreated successfully';
GO

-- Also recreate sp_RegisterUser to ensure it works
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_RegisterUser')
    DROP PROCEDURE sp_RegisterUser;
GO

CREATE PROCEDURE sp_RegisterUser
    @username NVARCHAR(100),
    @password_hash NVARCHAR(255),
    @full_name NVARCHAR(200),
    @email NVARCHAR(200),
    @role NVARCHAR(50),
    @new_user_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @new_user_id = 0;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if username exists
        IF EXISTS (SELECT 1 FROM Users WHERE username = @username)
        BEGIN
            RAISERROR('Username already exists', 16, 1);
            RETURN;
        END
        
        -- Check if email exists  
        IF EXISTS (SELECT 1 FROM Users WHERE email = @email)
        BEGIN
            RAISERROR('Email already registered', 16, 1);
            RETURN;
        END
        
        -- Insert user with is_active = 1
        INSERT INTO Users (username, password_hash, full_name, email, role, is_active, created_at)
        VALUES (@username, @password_hash, @full_name, @email, @role, 1, GETDATE());
        
        SET @new_user_id = SCOPE_IDENTITY();
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;
GO

PRINT '✓ sp_RegisterUser recreated successfully';
GO

-- Test: Show all users to verify
SELECT user_id, username, email, role, is_active, created_at, last_login 
FROM Users;
GO
