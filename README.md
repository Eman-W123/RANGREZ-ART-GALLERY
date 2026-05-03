# Rangrez Art Gallery

A desktop gallery management system built with WPF and SQL Server to manage artists, artworks, customers, exhibitions, and sales in one place.

## About

Rangrez Art Gallery is a complete art gallery operations project designed for real-world workflow simulation. The application combines a modern C# WPF interface with a SQL Server backend that uses stored procedures, views, triggers, and reporting queries.

It helps gallery staff:
- Manage artist profiles and artwork inventory
- Track customer records and purchase history
- Record sales with pricing and commission calculations
- Plan and monitor exhibitions
- View business reports for revenue, inventory, and artist performance

The project includes realistic seeded data and image support, making it suitable for both learning and demonstration.

## Tech Stack

- C# (.NET 8)
- WPF (Windows Desktop)
- SQL Server
- Microsoft.Data.SqlClient

## Project Structure

- ArtGalleryManagement.sln: Visual Studio solution
- ArtGalleryManagement/: Main WPF application
- *.sql scripts: Database creation, fixes, and seed data
- DATABASE_README.md: Database-focused details

## Getting Started

1. Open ArtGalleryManagement.sln in Visual Studio.
2. Run the SQL scripts to create and seed the database (start with the main schema script, then apply fix/data scripts as needed).
3. Verify the connection string in the application configuration.
4. Build and run the WPF project.

## Key Modules

- Artists Management
- Artworks Management
- Customers Management
- Sales Management
- Exhibitions Management
- Reports & Analytics
- Authentication

## Notes

- The project targets net8.0-windows.
- Artwork and exhibition images are included under the images directory.
- SQL scripts include business logic through stored procedures and triggers.
