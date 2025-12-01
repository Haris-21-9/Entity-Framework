using System;
using System.Linq;
using SmartMartApp.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartMartApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                using var context = new SmartMartContext();

                if (!context.Customers.Any())
                {
                    // Seed Customers
                    var c1 = new Customer { Name = "Aisha Khan", City = "Lahore" };
                    var c2 = new Customer { Name = "Bilal Ahmed", City = "Multan" };
                    var c3 = new Customer { Name = "Sara Ali", City = "Karachi" };

                    context.Customers.AddRange(c1, c2, c3);

                    // Seed Products
                    var p1 = new Product { ProductName = "Detergent", Category = "Household" };
                    var p2 = new Product { ProductName = "Rice", Category = "Grocery" };
                    var p3 = new Product { ProductName = "Notebook", Category = "Stationery" };
                    var p4 = new Product { ProductName = "Tea", Category = "Grocery" };

                    context.Products.AddRange(p1, p2, p3, p4);
                    context.SaveChanges();

                    // Seed Sales
                    context.SalesRecords.AddRange(
                        new SalesRecord { CustomerId = c1.CustomerId, ProductId = p1.ProductId, SaleDate = DateTime.Today.AddDays(-3) },
                        new SalesRecord { CustomerId = c1.CustomerId, ProductId = p2.ProductId, SaleDate = DateTime.Today.AddDays(-3) },
                        new SalesRecord { CustomerId = c2.CustomerId, ProductId = p3.ProductId, SaleDate = DateTime.Today.AddDays(-2) },
                        new SalesRecord { CustomerId = c3.CustomerId, ProductId = p4.ProductId, SaleDate = DateTime.Today.AddDays(-1) },
                        new SalesRecord { CustomerId = c1.CustomerId, ProductId = p3.ProductId, SaleDate = DateTime.Today }
                    );

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPurchases_Click(object? sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                using var context = new SmartMartContext();
                var result =
                    from c in context.Customers
                    join s in context.SalesRecords on c.CustomerId equals s.CustomerId
                    join p in context.Products on s.ProductId equals p.ProductId
                    select new
                    {
                        CustomerName = c.Name,
                        c.City,
                        ProductName = p.ProductName,
                        s.SaleDate
                    };
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnNoPurchases_Click(object? sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                using var context = new SmartMartContext();
                var result =
                    from c in context.Customers
                    join s in context.SalesRecords on c.CustomerId equals s.CustomerId into saleGroup
                    from sg in saleGroup.DefaultIfEmpty()
                    where sg == null
                    select new
                    {
                        CustomerName = c.Name,
                        c.City,
                        ProductName = "No Purchase",
                        SaleDate = (DateTime?)null
                    };
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnCustomerCounts_Click(object? sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                using var context = new SmartMartContext();
                var result =
                    from c in context.Customers
                    join s in context.SalesRecords on c.CustomerId equals s.CustomerId into saleGroup
                    select new
                    {
                        CustomerName = c.Name,
                        TotalPurchasedProducts = saleGroup.Count()
                    };
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnCategorySales_Click(object? sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                using var context = new SmartMartContext();
                var result =
                    (from s in context.SalesRecords
                     join p in context.Products on s.ProductId equals p.ProductId
                     group s by p.Category into g
                     select new
                     {
                         Category = g.Key,
                         TotalSales = g.Count()
                     })
                    .ToList();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
