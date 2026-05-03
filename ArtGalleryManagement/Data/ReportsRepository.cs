using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace ArtGalleryManagement.Data
{
    public class ReportsRepository
    {
        /// <summary>
        /// Gets sales report summary for a date range.
        /// </summary>
        public (int TotalSales, decimal TotalRevenue, decimal TotalCommission, decimal GalleryRevenue, decimal AvgSale) GetSalesReportSummary(DateTime? startDate = null, DateTime? endDate = null)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                // Use direct SQL query for reliability
                string query = @"
                    SELECT 
                        COUNT(*) as total_sales,
                        ISNULL(SUM(amount), 0) as total_revenue,
                        ISNULL(SUM(artist_commission), 0) as total_commission,
                        ISNULL(SUM(gallery_revenue), 0) as total_gallery_revenue,
                        CASE WHEN COUNT(*) > 0 THEN ISNULL(SUM(amount), 0) / COUNT(*) ELSE 0 END as average_sale_amount
                    FROM Sales
                    WHERE (@start_date IS NULL OR sale_date >= @start_date)
                      AND (@end_date IS NULL OR sale_date <= @end_date)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@start_date", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@end_date", (object?)endDate ?? DBNull.Value);

                    connection.Open();
                    
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                                reader.IsDBNull(1) ? 0 : reader.GetDecimal(1),
                                reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                                reader.IsDBNull(3) ? 0 : reader.GetDecimal(3),
                                reader.IsDBNull(4) ? 0 : reader.GetDecimal(4)
                            );
                        }
                    }
                }
            }
            return (0, 0, 0, 0, 0);
        }

        /// <summary>
        /// Gets monthly revenue breakdown for the current year.
        /// </summary>
        public List<(string Month, int Sales, decimal Revenue, decimal GalleryProfit)> GetMonthlyRevenue(int? year = null)
        {
            var data = new List<(string Month, int Sales, decimal Revenue, decimal GalleryProfit)>();
            
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_GetGalleryRevenueReport", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@year", year ?? DateTime.Now.Year);
                    command.Parameters.AddWithValue("@month", DBNull.Value);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add((
                                reader.GetString(reader.GetOrdinal("month_name")),
                                reader.GetInt32(reader.GetOrdinal("total_sales")),
                                reader.GetDecimal(reader.GetOrdinal("total_revenue")),
                                reader.GetDecimal(reader.GetOrdinal("total_gallery_profit"))
                            ));
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Gets payment method breakdown.
        /// </summary>
        public List<(string Method, int Count, decimal Total)> GetPaymentMethodBreakdown(int? year = null)
        {
            var data = new List<(string Method, int Count, decimal Total)>();
            
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_GetGalleryRevenueReport", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@year", year ?? DateTime.Now.Year);
                    command.Parameters.AddWithValue("@month", DBNull.Value);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        // Skip first result set (monthly breakdown)
                        reader.NextResult();
                        
                        while (reader.Read())
                        {
                            data.Add((
                                reader.IsDBNull(0) ? "Unknown" : reader.GetString(0),
                                reader.GetInt32(1),
                                reader.GetDecimal(2)
                            ));
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Gets top selling artists with their revenue.
        /// </summary>
        public List<(string ArtistName, int ArtworksSold, decimal TotalRevenue, decimal Commission)> GetTopArtists()
        {
            var data = new List<(string ArtistName, int ArtworksSold, decimal TotalRevenue, decimal Commission)>();
            
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"
                    SELECT TOP 10
                        ar.name AS artist_name,
                        COUNT(s.sale_id) AS artworks_sold,
                        SUM(s.amount) AS total_revenue,
                        SUM(s.artist_commission) AS total_commission
                    FROM Sales s
                    INNER JOIN Artworks a ON s.artwork_id = a.artwork_id
                    INNER JOIN Artists ar ON a.artist_id = ar.artist_id
                    GROUP BY ar.name
                    ORDER BY total_revenue DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add((
                                reader.GetString(0),
                                reader.GetInt32(1),
                                reader.GetDecimal(2),
                                reader.GetDecimal(3)
                            ));
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Gets inventory status breakdown by status.
        /// </summary>
        public List<(string Status, int Count, decimal TotalValue)> GetInventoryStatus()
        {
            var data = new List<(string Status, int Count, decimal TotalValue)>();
            
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"
                    SELECT 
                        status,
                        COUNT(*) AS count,
                        SUM(price) AS total_value
                    FROM Artworks
                    GROUP BY status
                    ORDER BY count DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add((
                                reader.GetString(0),
                                reader.GetInt32(1),
                                reader.GetDecimal(2)
                            ));
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Gets top customers by total spending.
        /// </summary>
        public List<(string CustomerName, int Purchases, decimal TotalSpent)> GetTopCustomers()
        {
            var data = new List<(string CustomerName, int Purchases, decimal TotalSpent)>();
            
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"
                    SELECT TOP 10
                        c.name,
                        COUNT(s.sale_id) AS purchases,
                        SUM(s.amount) AS total_spent
                    FROM Sales s
                    INNER JOIN Customers c ON s.customer_id = c.customer_id
                    GROUP BY c.name
                    ORDER BY total_spent DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add((
                                reader.GetString(0),
                                reader.GetInt32(1),
                                reader.GetDecimal(2)
                            ));
                        }
                    }
                }
            }
            return data;
        }
    }
}
