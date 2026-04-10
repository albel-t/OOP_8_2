using OOP_8_2;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_8_2
{
    public partial class SalesForm : Form
    {
        private DatabaseHelper dbHelper;
        private int? consignmentId;
        private ComboBox cmbProduct;
        private TextBox txtBuyerName, txtBuyerPhone, txtActualPrice, txtDiscount;
        private ComboBox cmbPaymentMethod;
        private DateTimePicker dtpSaleDate;
        private Label lblFinalPrice, lblProductInfo;

        public SalesForm(DatabaseHelper helper, int? consignmentId = null)
        {
            dbHelper = helper;  // ВАЖНО!
            InitializeComponent();
            this.consignmentId = consignmentId;
            LoadProducts();
            if (consignmentId.HasValue)
                LoadConsignmentData();
        }

        private void InitializeComponent()
        {
            this.Text = consignmentId.HasValue ? "Продажа комиссионного товара" : "Продажа товара";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int spacing = 40;

            // Информация о товаре (для комиссионного)
            if (consignmentId.HasValue)
            {
                lblProductInfo = new Label
                {
                    Location = new Point(20, y),
                    Size = new Size(430, 60),
                    BackColor = Color.LightYellow,
                    BorderStyle = BorderStyle.FixedSingle
                };
                y += 70;
            }

            // Товар
            var lblProduct = new Label { Text = "Товар:*", Location = new Point(20, y), Size = new Size(120, 25) };
            cmbProduct = new ComboBox { Location = new Point(150, y), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbProduct.SelectedIndexChanged += (s, e) => LoadProductPrice();
            y += spacing;

            // Покупатель
            var lblBuyer = new Label { Text = "Покупатель:*", Location = new Point(20, y), Size = new Size(120, 25) };
            txtBuyerName = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Телефон покупателя
            var lblPhone = new Label { Text = "Телефон:", Location = new Point(20, y), Size = new Size(120, 25) };
            txtBuyerPhone = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Дата продажи
            var lblDate = new Label { Text = "Дата продажи:*", Location = new Point(20, y), Size = new Size(120, 25) };
            dtpSaleDate = new DateTimePicker { Location = new Point(150, y), Width = 300, Format = DateTimePickerFormat.Short };
            dtpSaleDate.Value = DateTime.Now;
            y += spacing;

            // Цена
            var lblPrice = new Label { Text = "Цена (руб):*", Location = new Point(20, y), Size = new Size(120, 25) };
            txtActualPrice = new TextBox { Location = new Point(150, y), Width = 300 };
            txtActualPrice.TextChanged += (s, e) => CalculateFinalPrice();
            y += spacing;

            // Скидка
            var lblDiscount = new Label { Text = "Скидка (%):", Location = new Point(20, y), Size = new Size(120, 25) };
            txtDiscount = new TextBox { Location = new Point(150, y), Width = 300, Text = "0" };
            txtDiscount.TextChanged += (s, e) => CalculateFinalPrice();
            y += spacing;

            // Итоговая цена
            var lblFinal = new Label { Text = "Итого к оплате:", Location = new Point(20, y), Size = new Size(120, 25), Font = new Font("Arial", 10, FontStyle.Bold) };
            lblFinalPrice = new Label { Text = "0.00 руб.", Location = new Point(150, y), Size = new Size(300, 25), Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.Green };
            y += spacing;

            // Способ оплаты
            var lblPayment = new Label { Text = "Способ оплаты:*", Location = new Point(20, y), Size = new Size(120, 25) };
            cmbPaymentMethod = new ComboBox { Location = new Point(150, y), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPaymentMethod.Items.AddRange(new object[] { "Наличные", "Карта", "Безналичный расчет" });
            cmbPaymentMethod.SelectedIndex = 0;
            y += spacing + 20;

            var btnSave = new Button { Text = "Продать", Location = new Point(150, y), Size = new Size(100, 35), BackColor = Color.Green, ForeColor = Color.White };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(270, y), Size = new Size(100, 35) };

            btnSave.Click += (s, e) => SaveSale();
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblProduct, cmbProduct, lblBuyer, txtBuyerName,
                lblPhone, txtBuyerPhone, lblDate, dtpSaleDate,
                lblPrice, txtActualPrice, lblDiscount, txtDiscount,
                lblFinal, lblFinalPrice, lblPayment, cmbPaymentMethod,
                btnSave, btnCancel
            });

            if (lblProductInfo != null)
                this.Controls.Add(lblProductInfo);
        }

        private void LoadProducts()
        {
            string query;
            if (consignmentId.HasValue)
            {
                // Для комиссионного товара - конкретное изделие
                query = @"SELECT p.ProductID, p.ProductName, p.Price, p.ProductType, p.Material, p.Weight
                         FROM ConsignmentJournal c
                         JOIN Products p ON c.ProductID = p.ProductID
                         WHERE c.ConsignmentID = @id";
                var dt = dbHelper.ExecuteQuery(query, new[] { new SqlParameter("@id", consignmentId) });
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember = "ProductID";
                cmbProduct.DataSource = dt;
                cmbProduct.Enabled = false;
            }
            else
            {
                // Для собственного товара
                query = "SELECT ProductID, ProductName, Price, ProductType, Material, Weight FROM Products";
                var dt = dbHelper.ExecuteQuery(query);
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember = "ProductID";
                cmbProduct.DataSource = dt;
            }
        }

        private void LoadConsignmentData()
        {
            var dt = dbHelper.ExecuteQuery(@"SELECT p.ProductName, p.ProductType, p.Material, p.Weight, c.SellingPrice, 
                                            CONCAT(cn.LastName, ' ', cn.FirstName) AS Consignor
                                            FROM ConsignmentJournal c
                                            JOIN Products p ON c.ProductID = p.ProductID
                                            JOIN Consignors cn ON c.ConsignorID = cn.ConsignorID
                                            WHERE c.ConsignmentID = @id",
                                            new[] { new SqlParameter("@id", consignmentId) });
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                lblProductInfo.Text = $"Товар: {row["ProductName"]}\n" +
                                     $"Тип: {row["ProductType"]}, Материал: {row["Material"]}, Вес: {row["Weight"]}г\n" +
                                     $"Комитент: {row["Consignor"]}, Цена: {Convert.ToDecimal(row["SellingPrice"]):N2} руб.";
                txtActualPrice.Text = row["SellingPrice"].ToString();
                txtActualPrice.Enabled = false;
            }
        }

        private void LoadProductPrice()
        {
            if (cmbProduct.SelectedValue != null && !consignmentId.HasValue)
            {
                DataTable dt = dbHelper.ExecuteQuery("SELECT Price FROM Products WHERE ProductID = @id",
                    new[] { new SqlParameter("@id", cmbProduct.SelectedValue) });
                if (dt.Rows.Count > 0)
                {
                    txtActualPrice.Text = dt.Rows[0]["Price"].ToString();
                }
            }
        }

        private void CalculateFinalPrice()
        {
            if (decimal.TryParse(txtActualPrice.Text, out decimal price) &&
                decimal.TryParse(txtDiscount.Text, out decimal discount))
            {
                decimal finalPrice = price * (100 - discount) / 100;
                lblFinalPrice.Text = finalPrice.ToString("N2") + " руб.";
            }
        }

        private void SaveSale()
        {
            if (cmbProduct.SelectedValue == null || string.IsNullOrEmpty(txtBuyerName.Text) ||
                string.IsNullOrEmpty(txtActualPrice.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtActualPrice.Text, out decimal price))
            {
                MessageBox.Show("Некорректная цена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal discount = string.IsNullOrEmpty(txtDiscount.Text) ? 0 : decimal.Parse(txtDiscount.Text);
            decimal finalPrice = price * (100 - discount) / 100;

            try
            {
                string receiptNumber = "ЧЕК" + DateTime.Now.ToString("yyyyMMddHHmmss");

                dbHelper.ExecuteNonQuery(@"INSERT INTO SalesJournal 
                    (ProductID, ConsignmentID, SaleDate, BuyerName, BuyerPhone, ActualPrice, Discount, PaymentMethod, ReceiptNumber) 
                    VALUES (@productId, @consignmentId, @date, @buyerName, @buyerPhone, @price, @discount, @payment, @receipt)",
                    new[] {
                        new SqlParameter("@productId", cmbProduct.SelectedValue),
                        new SqlParameter("@consignmentId", consignmentId.HasValue ? (object)consignmentId.Value : DBNull.Value),
                        new SqlParameter("@date", dtpSaleDate.Value),
                        new SqlParameter("@buyerName", txtBuyerName.Text),
                        new SqlParameter("@buyerPhone", txtBuyerPhone.Text),
                        new SqlParameter("@price", finalPrice),
                        new SqlParameter("@discount", discount),
                        new SqlParameter("@payment", cmbPaymentMethod.SelectedItem.ToString()),
                        new SqlParameter("@receipt", receiptNumber)
                    });

                // Если это комиссионный товар - обновляем статус
                if (consignmentId.HasValue)
                {
                    dbHelper.ExecuteNonQuery("UPDATE ConsignmentJournal SET Status = 'Продано' WHERE ConsignmentID = @id",
                        new[] { new SqlParameter("@id", consignmentId) });
                }

                MessageBox.Show($"Продажа успешно оформлена!\nЧек №: {receiptNumber}\nСумма: {finalPrice:N2} руб.",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}