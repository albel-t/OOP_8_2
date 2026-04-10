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
    public partial class ConsignmentForm : Form
    {
        private DatabaseHelper dbHelper;
        private ComboBox cmbProduct, cmbConsignor;
        private DateTimePicker dtpDate;
        private TextBox txtSellingPrice, txtCommission;
        private Label lblCommissionPercent;

        public ConsignmentForm(DatabaseHelper helper)
        {
            InitializeComponent();
            dbHelper = helper;
            LoadComboBoxes();
        }

        private void InitializeComponent()
        {
            this.Text = "Оформление сдачи на комиссию";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int spacing = 40;

            // Изделие
            var lblProduct = new Label { Text = "Изделие:*", Location = new Point(20, y), Size = new Size(120, 25) };
            cmbProduct = new ComboBox { Location = new Point(150, y), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            y += spacing;

            // Комитент
            var lblConsignor = new Label { Text = "Комитент:*", Location = new Point(20, y), Size = new Size(120, 25) };
            cmbConsignor = new ComboBox { Location = new Point(150, y), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbConsignor.SelectedIndexChanged += (s, e) => LoadCommissionPercent();
            y += spacing;

            // Процент комиссии
            lblCommissionPercent = new Label { Text = "Комиссия: --%", Location = new Point(20, y), Size = new Size(250, 25), ForeColor = Color.Blue };
            y += spacing;

            // Дата сдачи
            var lblDate = new Label { Text = "Дата сдачи:*", Location = new Point(20, y), Size = new Size(120, 25) };
            dtpDate = new DateTimePicker { Location = new Point(150, y), Width = 250, Format = DateTimePickerFormat.Short };
            dtpDate.Value = DateTime.Now;
            y += spacing;

            // Цена продажи
            var lblPrice = new Label { Text = "Цена продажи (руб):*", Location = new Point(20, y), Size = new Size(120, 25) };
            txtSellingPrice = new TextBox { Location = new Point(150, y), Width = 250 };
            txtSellingPrice.TextChanged += (s, e) => CalculateCommission();
            y += spacing;

            // Сумма комиссии
            var lblCommission = new Label { Text = "Сумма комиссии:", Location = new Point(20, y), Size = new Size(120, 25) };
            txtCommission = new TextBox { Location = new Point(150, y), Width = 250, ReadOnly = true, BackColor = SystemColors.Control };
            y += spacing + 20;

            var btnSave = new Button { Text = "Оформить", Location = new Point(150, y), Size = new Size(100, 35) };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(270, y), Size = new Size(100, 35) };

            btnSave.Click += (s, e) => SaveConsignment();
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblProduct, cmbProduct, lblConsignor, cmbConsignor,
                lblCommissionPercent, lblDate, dtpDate,
                lblPrice, txtSellingPrice, lblCommission, txtCommission,
                btnSave, btnCancel
            });
        }

        private void LoadComboBoxes()
        {
            // Загрузка изделий (только те, которые еще не на комиссии)
            DataTable products = dbHelper.ExecuteQuery(
                "SELECT ProductID, ProductName FROM Products WHERE ProductID NOT IN (SELECT ProductID FROM ConsignmentJournal WHERE Status = 'На продаже')");
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
            cmbProduct.DataSource = products;

            // Загрузка комитентов
            DataTable consignors = dbHelper.ExecuteQuery("SELECT ConsignorID, LastName + ' ' + FirstName AS FullName FROM Consignors");
            cmbConsignor.DisplayMember = "FullName";
            cmbConsignor.ValueMember = "ConsignorID";
            cmbConsignor.DataSource = consignors;
        }

        private void LoadCommissionPercent()
        {
            if (cmbConsignor.SelectedValue != null)
            {
                DataTable dt = dbHelper.ExecuteQuery("SELECT CommissionPercent FROM Consignors WHERE ConsignorID = @id",
                    new[] { new SqlParameter("@id", cmbConsignor.SelectedValue) });
                if (dt.Rows.Count > 0)
                {
                    decimal percent = Convert.ToDecimal(dt.Rows[0]["CommissionPercent"]);
                    lblCommissionPercent.Text = $"Комиссия: {percent}%";
                    CalculateCommission();
                }
            }
        }

        private void CalculateCommission()
        {
            if (cmbConsignor.SelectedValue != null && !string.IsNullOrEmpty(txtSellingPrice.Text))
            {
                DataTable dt = dbHelper.ExecuteQuery("SELECT CommissionPercent FROM Consignors WHERE ConsignorID = @id",
                    new[] { new SqlParameter("@id", cmbConsignor.SelectedValue) });
                if (dt.Rows.Count > 0 && decimal.TryParse(txtSellingPrice.Text, out decimal price))
                {
                    decimal percent = Convert.ToDecimal(dt.Rows[0]["CommissionPercent"]);
                    decimal commission = price * percent / 100;
                    txtCommission.Text = commission.ToString("N2");
                }
            }
        }

        private void SaveConsignment()
        {
            if (cmbProduct.SelectedValue == null || cmbConsignor.SelectedValue == null ||
                string.IsNullOrEmpty(txtSellingPrice.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSellingPrice.Text, out decimal price))
            {
                MessageBox.Show("Некорректная цена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal commission = decimal.Parse(txtCommission.Text);

                dbHelper.ExecuteNonQuery(@"INSERT INTO ConsignmentJournal 
                    (ProductID, ConsignorID, ConsignmentDate, SellingPrice, CommissionAmount, Status) 
                    VALUES (@productId, @consignorId, @date, @price, @commission, 'На продаже')",
                    new[] {
                        new SqlParameter("@productId", cmbProduct.SelectedValue),
                        new SqlParameter("@consignorId", cmbConsignor.SelectedValue),
                        new SqlParameter("@date", dtpDate.Value),
                        new SqlParameter("@price", price),
                        new SqlParameter("@commission", commission)
                    });

                MessageBox.Show("Сдача на комиссию успешно оформлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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