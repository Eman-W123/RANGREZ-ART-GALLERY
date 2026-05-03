using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using ArtGalleryManagement.Data;

namespace ArtGalleryManagement.Views
{
    public partial class ReportsView : Page
    {
        private readonly ReportsRepository _reportsRepository;

        public ReportsView()
        {
            InitializeComponent();
            _reportsRepository = new ReportsRepository();
            LoadReportData();
        }

        private void LoadReportData()
        {
            try
            {
                LoadSummaryCards();
                LoadMonthlyRevenue();
                LoadPaymentMethods();
                LoadTopArtists();
                LoadTopCustomers();
                LoadInventoryStatus();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading reports: {ex.Message}");
            }
        }

        private void LoadSummaryCards()
        {
            try
            {
                var summary = _reportsRepository.GetSalesReportSummary();
                TotalRevenueText.Text = FormatCurrency(summary.TotalRevenue);
                TotalSalesText.Text = summary.TotalSales.ToString("N0");
                GalleryProfitText.Text = FormatCurrency(summary.GalleryRevenue);
                AvgSaleText.Text = FormatCurrency(summary.AvgSale);
            }
            catch
            {
                TotalRevenueText.Text = "PKR 0";
                TotalSalesText.Text = "0";
                GalleryProfitText.Text = "PKR 0";
                AvgSaleText.Text = "PKR 0";
            }
        }

        private string FormatCurrency(decimal amount)
        {
            // Format numbers with proper abbreviations for better display
            if (amount >= 10000000) // 10M+
                return $"PKR {amount / 1000000:F1}M";
            else if (amount >= 1000000) // 1M+
                return $"PKR {amount / 1000000:F1}M";
            else if (amount >= 100000) // 100K+
                return $"PKR {amount / 1000:F0}K";
            else if (amount >= 10000) // 10K+
                return $"PKR {amount / 1000:F0}K";
            else
                return $"PKR {amount:N0}";
        }

        private void LoadMonthlyRevenue()
        {
            try
            {
                var data = _reportsRepository.GetMonthlyRevenue();
                var maxRevenue = data.Any() ? data.Max(d => d.Revenue) : 1;

                var items = data.Take(6).Select(d => new
                {
                    Month = d.Month.Substring(0, 3),
                    Revenue = d.Revenue,
                    RevenueFormatted = FormatCurrency(d.Revenue),
                    BarWidth = maxRevenue > 0 ? (double)(d.Revenue / maxRevenue * 150) : 0
                }).ToList();

                MonthlyRevenueList.ItemsSource = items;
            }
            catch
            {
                MonthlyRevenueList.ItemsSource = new List<object>();
            }
        }

        private void LoadPaymentMethods()
        {
            try
            {
                var data = _reportsRepository.GetPaymentMethodBreakdown();
                var items = data.Select(d => new
                {
                    Method = d.Method,
                    Count = d.Count,
                    Total = d.Total,
                    CountFormatted = $"{d.Count} transactions",
                    TotalFormatted = FormatCurrency(d.Total)
                }).ToList();

                PaymentMethodsList.ItemsSource = items;
            }
            catch
            {
                PaymentMethodsList.ItemsSource = new List<object>();
            }
        }

        private void LoadTopArtists()
        {
            try
            {
                var data = _reportsRepository.GetTopArtists();
                int rank = 1;
                var items = data.Take(5).Select(d => new
                {
                    Rank = $"{rank++}.",
                    Name = d.ArtistName,
                    ArtworksSold = d.ArtworksSold,
                    SoldText = $"{d.ArtworksSold} artworks sold",
                    Revenue = d.TotalRevenue,
                    RevenueFormatted = $"PKR {d.TotalRevenue:N0}"
                }).ToList();

                TopArtistsList.ItemsSource = items;
            }
            catch
            {
                TopArtistsList.ItemsSource = new List<object>();
            }
        }

        private void LoadTopCustomers()
        {
            try
            {
                var data = _reportsRepository.GetTopCustomers();
                int rank = 1;
                var items = data.Take(5).Select(d => new
                {
                    Rank = $"{rank++}.",
                    Name = d.CustomerName,
                    Purchases = d.Purchases,
                    PurchasesText = $"{d.Purchases} purchases",
                    TotalSpent = d.TotalSpent,
                    SpentFormatted = $"PKR {d.TotalSpent:N0}"
                }).ToList();

                TopCustomersList.ItemsSource = items;
            }
            catch
            {
                TopCustomersList.ItemsSource = new List<object>();
            }
        }

        private void LoadInventoryStatus()
        {
            try
            {
                var data = _reportsRepository.GetInventoryStatus();
                var items = data.Select(d => new
                {
                    Status = d.Status,
                    Count = d.Count,
                    TotalValue = d.TotalValue,
                    ValueFormatted = $"PKR {d.TotalValue:N0}",
                    StatusColor = GetStatusColor(d.Status)
                }).ToList();

                InventoryStatusList.ItemsSource = items;
            }
            catch
            {
                InventoryStatusList.ItemsSource = new List<object>();
            }
        }

        private SolidColorBrush GetStatusColor(string status)
        {
            return status.ToLower() switch
            {
                "available" => new SolidColorBrush(Color.FromRgb(232, 245, 233)), // Light green
                "sold" => new SolidColorBrush(Color.FromRgb(255, 243, 224)), // Light orange
                "reserved" => new SolidColorBrush(Color.FromRgb(227, 242, 253)), // Light blue
                "on display" => new SolidColorBrush(Color.FromRgb(243, 229, 245)), // Light purple
                _ => new SolidColorBrush(Color.FromRgb(248, 249, 250)) // Light gray
            };
        }
    }
}
