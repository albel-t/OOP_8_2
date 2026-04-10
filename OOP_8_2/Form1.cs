using OOP_8_2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_8_2
    {
        public partial class Form1 : Form
        {
            private DatabaseHelper dbHelper;

            public Form1()
            {
                dbHelper = new DatabaseHelper(); // ВАЖНО: инициализация здесь!
                InitializeComponent();
            }

            private void InitializeComponent()
            {
                this.Text = "Ювелирный магазин - Система управления";
                this.Size = new Size(1200, 700);
                this.StartPosition = FormStartPosition.CenterScreen;

                TabControl mainTabControl = new TabControl();
                mainTabControl.Dock = DockStyle.Fill;

                // Добавляем вкладки
                mainTabControl.TabPages.Add(CreateProductsTab());
                mainTabControl.TabPages.Add(CreateConsignorsTab());
                mainTabControl.TabPages.Add(CreateConsignmentTab());
                mainTabControl.TabPages.Add(CreateSalesTab());
                mainTabControl.TabPages.Add(CreateReportsTab());

                this.Controls.Add(mainTabControl);
            }

            private TabPage CreateProductsTab()
            {
                TabPage page = new TabPage("Товары");

                DataGridView dgvProducts = new DataGridView { Dock = DockStyle.Fill };
                Button btnAdd = new Button { Text = "Добавить", Location = new Point(10, 10), Size = new Size(100, 30) };
                Button btnEdit = new Button { Text = "Редактировать", Location = new Point(120, 10), Size = new Size(100, 30) };
                Button btnDelete = new Button { Text = "Удалить", Location = new Point(230, 10), Size = new Size(100, 30) };
                Button btnRefresh = new Button { Text = "Обновить", Location = new Point(340, 10), Size = new Size(100, 30) };

                Panel panel = new Panel { Dock = DockStyle.Top, Height = 50 };
                panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh });

                page.Controls.Add(dgvProducts);
                page.Controls.Add(panel);
                dgvProducts.Top = 50;

                LoadProducts(dgvProducts);

                btnRefresh.Click += (s, e) => LoadProducts(dgvProducts);
                btnAdd.Click += (s, e) =>
                {
                    ProductForm form = new ProductForm(dbHelper);
                    form.ShowDialog();
                    LoadProducts(dgvProducts);
                };
                btnEdit.Click += (s, e) =>
                {
                    if (dgvProducts.CurrentRow != null)
                    {
                        int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);
                        ProductForm form = new ProductForm(dbHelper, id);
                        form.ShowDialog();
                        LoadProducts(dgvProducts);
                    }
                };
                btnDelete.Click += (s, e) =>
                {
                    if (dgvProducts.CurrentRow != null && MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);
                        dbHelper.ExecuteNonQuery("DELETE FROM Products WHERE ProductID = @id",
                            new[] { new SqlParameter("@id", id) });
                        LoadProducts(dgvProducts);
                    }
                };

                return page;
            }

            private void LoadProducts(DataGridView dgv)
            {
                DataTable dt = dbHelper.ExecuteQuery("SELECT * FROM Products");
                dgv.DataSource = dt;
                dgv.AutoResizeColumns();
            }

            private TabPage CreateConsignorsTab()
            {
                TabPage page = new TabPage("Комитенты");

                DataGridView dgvConsignors = new DataGridView { Dock = DockStyle.Fill };
                Button btnAdd = new Button { Text = "Добавить", Location = new Point(10, 10), Size = new Size(100, 30) };
                Button btnEdit = new Button { Text = "Редактировать", Location = new Point(120, 10), Size = new Size(100, 30) };
                Button btnDelete = new Button { Text = "Удалить", Location = new Point(230, 10), Size = new Size(100, 30) };
                Button btnRefresh = new Button { Text = "Обновить", Location = new Point(340, 10), Size = new Size(100, 30) };

                Panel panel = new Panel { Dock = DockStyle.Top, Height = 50 };
                panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh });

                page.Controls.Add(dgvConsignors);
                page.Controls.Add(panel);
                dgvConsignors.Top = 50;

                LoadConsignors(dgvConsignors);

                btnRefresh.Click += (s, e) => LoadConsignors(dgvConsignors);
                btnAdd.Click += (s, e) =>
                {
                    ConsignorForm form = new ConsignorForm(dbHelper);
                    form.ShowDialog();
                    LoadConsignors(dgvConsignors);
                };
                btnEdit.Click += (s, e) =>
                {
                    if (dgvConsignors.CurrentRow != null)
                    {
                        int id = Convert.ToInt32(dgvConsignors.CurrentRow.Cells["ConsignorID"].Value);
                        ConsignorForm form = new ConsignorForm(dbHelper, id);
                        form.ShowDialog();
                        LoadConsignors(dgvConsignors);
                    }
                };
                btnDelete.Click += (s, e) =>
                {
                    if (dgvConsignors.CurrentRow != null && MessageBox.Show("Удалить комитента?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        int id = Convert.ToInt32(dgvConsignors.CurrentRow.Cells["ConsignorID"].Value);
                        dbHelper.ExecuteNonQuery("DELETE FROM Consignors WHERE ConsignorID = @id",
                            new[] { new SqlParameter("@id", id) });
                        LoadConsignors(dgvConsignors);
                    }
                };

                return page;
            }

            private void LoadConsignors(DataGridView dgv)
            {
                DataTable dt = dbHelper.ExecuteQuery("SELECT * FROM Consignors");
                dgv.DataSource = dt;
                dgv.AutoResizeColumns();
            }

            private TabPage CreateConsignmentTab()
            {
                TabPage page = new TabPage("Сдача на комиссию");

                DataGridView dgvConsignment = new DataGridView { Dock = DockStyle.Fill };
                Button btnAdd = new Button { Text = "Оформить сдачу", Location = new Point(10, 10), Size = new Size(120, 30) };
                Button btnRefresh = new Button { Text = "Обновить", Location = new Point(140, 10), Size = new Size(100, 30) };
                Button btnMarkSold = new Button { Text = "Отметить проданным", Location = new Point(250, 10), Size = new Size(150, 30) };

                Panel panel = new Panel { Dock = DockStyle.Top, Height = 50 };
                panel.Controls.AddRange(new Control[] { btnAdd, btnRefresh, btnMarkSold });

                page.Controls.Add(dgvConsignment);
                page.Controls.Add(panel);
                dgvConsignment.Top = 50;

                LoadConsignment(dgvConsignment);

                btnRefresh.Click += (s, e) => LoadConsignment(dgvConsignment);
                btnAdd.Click += (s, e) =>
                {
                    ConsignmentForm form = new ConsignmentForm(dbHelper);
                    form.ShowDialog();
                    LoadConsignment(dgvConsignment);
                };
                btnMarkSold.Click += (s, e) =>
                {
                    if (dgvConsignment.CurrentRow != null)
                    {
                        int id = Convert.ToInt32(dgvConsignment.CurrentRow.Cells["ConsignmentID"].Value);
                        SalesForm form = new SalesForm(dbHelper, id);
                        form.ShowDialog();
                        LoadConsignment(dgvConsignment);
                    }
                };

                return page;
            }

            private void LoadConsignment(DataGridView dgv)
            {
                string query = @"SELECT c.ConsignmentID, p.ProductName, 
                            CONCAT(cons.LastName, ' ', cons.FirstName) AS Consignor,
                            c.ConsignmentDate, c.SellingPrice, c.Status
                            FROM ConsignmentJournal c
                            JOIN Products p ON c.ProductID = p.ProductID
                            JOIN Consignors cons ON c.ConsignorID = cons.ConsignorID";
                DataTable dt = dbHelper.ExecuteQuery(query);
                dgv.DataSource = dt;
                dgv.AutoResizeColumns();
            }

            private TabPage CreateSalesTab()
            {
                TabPage page = new TabPage("Продажи");

                DataGridView dgvSales = new DataGridView { Dock = DockStyle.Fill };
                Button btnRefresh = new Button { Text = "Обновить", Location = new Point(10, 10), Size = new Size(100, 30) };
                Button btnAddSale = new Button { Text = "Новая продажа", Location = new Point(120, 10), Size = new Size(120, 30) };

                Panel panel = new Panel { Dock = DockStyle.Top, Height = 50 };
                panel.Controls.AddRange(new Control[] { btnRefresh, btnAddSale });

                page.Controls.Add(dgvSales);
                page.Controls.Add(panel);
                dgvSales.Top = 50;

                LoadSales(dgvSales);
                btnRefresh.Click += (s, e) => LoadSales(dgvSales);
                btnAddSale.Click += (s, e) =>
                {
                    SalesForm form = new SalesForm(dbHelper);
                    form.ShowDialog();
                    LoadSales(dgvSales);
                };

                return page;
            }

            private void LoadSales(DataGridView dgv)
            {
                string query = @"SELECT s.SaleID, p.ProductName, s.SaleDate, 
                            s.BuyerName, s.ActualPrice, s.PaymentMethod
                            FROM SalesJournal s
                            JOIN Products p ON s.ProductID = p.ProductID
                            ORDER BY s.SaleDate DESC";
                DataTable dt = dbHelper.ExecuteQuery(query);
                dgv.DataSource = dt;
                dgv.AutoResizeColumns();
            }

            private TabPage CreateReportsTab()
            {
                TabPage page = new TabPage("Отчеты");

                RichTextBox rtbReport = new RichTextBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 10) };
                Button btnGenerate = new Button { Text = "Сформировать отчет", Location = new Point(10, 10), Size = new Size(150, 30) };
                DateTimePicker dtpStart = new DateTimePicker { Location = new Point(170, 10), Size = new Size(120, 30), Format = DateTimePickerFormat.Short };
                DateTimePicker dtpEnd = new DateTimePicker { Location = new Point(300, 10), Size = new Size(120, 30), Format = DateTimePickerFormat.Short };
                Label lblStart = new Label { Text = "С:", Location = new Point(150, 15), AutoSize = true };
                Label lblEnd = new Label { Text = "По:", Location = new Point(280, 15), AutoSize = true };

                Panel panel = new Panel { Dock = DockStyle.Top, Height = 50 };
                panel.Controls.AddRange(new Control[] { btnGenerate, dtpStart, dtpEnd, lblStart, lblEnd });

                page.Controls.Add(rtbReport);
                page.Controls.Add(panel);
                rtbReport.Top = 50;

                btnGenerate.Click += (s, e) =>
                {
                    GenerateReport(rtbReport, dtpStart.Value, dtpEnd.Value);
                };

                return page;
            }

            private void GenerateReport(RichTextBox rtb, DateTime startDate, DateTime endDate)
            {
                rtb.Clear();
                rtb.AppendText($"ОТЧЕТ О ПРОДАЖАХ\n");
                rtb.AppendText($"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}\n");
                rtb.AppendText(new string('=', 80) + "\n\n");

                string query = @"SELECT p.ProductName, p.ProductType, s.SaleDate, 
                            s.BuyerName, s.ActualPrice, s.PaymentMethod,
                            c.ConsignmentID
                            FROM SalesJournal s
                            JOIN Products p ON s.ProductID = p.ProductID
                            LEFT JOIN ConsignmentJournal c ON s.ConsignmentID = c.ConsignmentID
                            WHERE s.SaleDate BETWEEN @start AND @end
                            ORDER BY s.SaleDate";

                var parameters = new[]
                {
                new SqlParameter("@start", startDate),
                new SqlParameter("@end", endDate)
            };

                DataTable dt = dbHelper.ExecuteQuery(query, parameters);

                decimal totalSales = 0;
                int consignmentCount = 0;
                int ownGoodsCount = 0;

                foreach (DataRow row in dt.Rows)
                {
                    rtb.AppendText($"Дата: {Convert.ToDateTime(row["SaleDate"]):dd.MM.yyyy}\n");
                    rtb.AppendText($"Изделие: {row["ProductName"]} ({row["ProductType"]})\n");
                    rtb.AppendText($"Покупатель: {row["BuyerName"]}\n");
                    rtb.AppendText($"Сумма: {Convert.ToDecimal(row["ActualPrice"]):N2} руб.\n");
                    rtb.AppendText($"Оплата: {row["PaymentMethod"]}\n");

                    if (row["ConsignmentID"] != DBNull.Value)
                    {
                        rtb.AppendText($"Тип: КОМИССИОННЫЙ ТОВАР\n");
                        consignmentCount++;
                    }
                    else
                    {
                        rtb.AppendText($"Тип: СОБСТВЕННЫЙ ТОВАР\n");
                        ownGoodsCount++;
                    }

                    rtb.AppendText(new string('-', 50) + "\n");
                    totalSales += Convert.ToDecimal(row["ActualPrice"]);
                }

                rtb.AppendText($"\nИТОГО ПРОДАЖ: {totalSales:N2} руб.\n");
                rtb.AppendText($"Количество продаж: {dt.Rows.Count}\n");
                rtb.AppendText($"Из них комиссионных: {consignmentCount}\n");
                rtb.AppendText($"Собственных товаров: {ownGoodsCount}\n");
            }
        }
    }