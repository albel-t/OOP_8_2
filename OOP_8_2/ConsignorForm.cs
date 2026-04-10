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
    public partial class ConsignorForm : Form
    {
        private DatabaseHelper dbHelper;
        private int? consignorId;
        private TextBox txtLastName, txtFirstName, txtMiddleName, txtPhone, txtEmail, txtAddress, txtPassport, txtCommissionPercent;

        public ConsignorForm(DatabaseHelper helper, int? id = null)
        {
            dbHelper = helper;  // ВАЖНО!
            InitializeComponent();
            consignorId = id;
            if (id.HasValue)
                LoadConsignor();
        }
        private void InitializeComponent()
        {
            this.Text = consignorId.HasValue ? "Редактирование комитента" : "Новый комитент";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int spacing = 38;

            // Фамилия
            var lblLastName = new Label { Text = "Фамилия:*", Location = new Point(20, y), Size = new Size(120, 25) };
            txtLastName = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Имя
            var lblFirstName = new Label { Text = "Имя:*", Location = new Point(20, y), Size = new Size(120, 25) };
            txtFirstName = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Отчество
            var lblMiddleName = new Label { Text = "Отчество:", Location = new Point(20, y), Size = new Size(120, 25) };
            txtMiddleName = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Телефон
            var lblPhone = new Label { Text = "Телефон:*", Location = new Point(20, y), Size = new Size(120, 25) };
            txtPhone = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Email
            var lblEmail = new Label { Text = "Email:", Location = new Point(20, y), Size = new Size(120, 25) };
            txtEmail = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Адрес
            var lblAddress = new Label { Text = "Адрес:", Location = new Point(20, y), Size = new Size(120, 25) };
            txtAddress = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Паспортные данные
            var lblPassport = new Label { Text = "Паспорт:", Location = new Point(20, y), Size = new Size(120, 25) };
            txtPassport = new TextBox { Location = new Point(150, y), Width = 300 };
            y += spacing;

            // Комиссия
            var lblCommission = new Label { Text = "Комиссия (%):", Location = new Point(20, y), Size = new Size(120, 25) };
            txtCommissionPercent = new TextBox { Location = new Point(150, y), Width = 300, Text = "10" };
            y += spacing + 30;

            var btnSave = new Button { Text = "Сохранить", Location = new Point(150, y), Size = new Size(100, 35) };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(270, y), Size = new Size(100, 35) };

            btnSave.Click += (s, e) => SaveConsignor();
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblLastName, txtLastName, lblFirstName, txtFirstName,
                lblMiddleName, txtMiddleName, lblPhone, txtPhone,
                lblEmail, txtEmail, lblAddress, txtAddress,
                lblPassport, txtPassport, lblCommission, txtCommissionPercent,
                btnSave, btnCancel
            });
        }

        private void LoadConsignor()
        {
            DataTable dt = dbHelper.ExecuteQuery("SELECT * FROM Consignors WHERE ConsignorID = @id",
                new[] { new SqlParameter("@id", consignorId) });
            if (dt.Rows.Count > 0)
            {
                txtLastName.Text = dt.Rows[0]["LastName"].ToString();
                txtFirstName.Text = dt.Rows[0]["FirstName"].ToString();
                txtMiddleName.Text = dt.Rows[0]["MiddleName"].ToString();
                txtPhone.Text = dt.Rows[0]["Phone"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtAddress.Text = dt.Rows[0]["Address"].ToString();
                txtPassport.Text = dt.Rows[0]["PassportData"].ToString();
                txtCommissionPercent.Text = dt.Rows[0]["CommissionPercent"].ToString();
            }
        }

        private void SaveConsignor()
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Фамилия, Имя, Телефон)!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (consignorId.HasValue)
                {
                    dbHelper.ExecuteNonQuery(@"UPDATE Consignors SET LastName=@lastName, FirstName=@firstName, 
                        MiddleName=@middleName, Phone=@phone, Email=@email, Address=@address, 
                        PassportData=@passport, CommissionPercent=@commission WHERE ConsignorID=@id",
                        new[] {
                            new SqlParameter("@lastName", txtLastName.Text),
                            new SqlParameter("@firstName", txtFirstName.Text),
                            new SqlParameter("@middleName", txtMiddleName.Text),
                            new SqlParameter("@phone", txtPhone.Text),
                            new SqlParameter("@email", txtEmail.Text),
                            new SqlParameter("@address", txtAddress.Text),
                            new SqlParameter("@passport", txtPassport.Text),
                            new SqlParameter("@commission", decimal.Parse(txtCommissionPercent.Text)),
                            new SqlParameter("@id", consignorId)
                        });
                }
                else
                {
                    dbHelper.ExecuteNonQuery(@"INSERT INTO Consignors (LastName, FirstName, MiddleName, Phone, Email, Address, PassportData, CommissionPercent) 
                        VALUES (@lastName, @firstName, @middleName, @phone, @email, @address, @passport, @commission)",
                        new[] {
                            new SqlParameter("@lastName", txtLastName.Text),
                            new SqlParameter("@firstName", txtFirstName.Text),
                            new SqlParameter("@middleName", txtMiddleName.Text),
                            new SqlParameter("@phone", txtPhone.Text),
                            new SqlParameter("@email", txtEmail.Text),
                            new SqlParameter("@address", txtAddress.Text),
                            new SqlParameter("@passport", txtPassport.Text),
                            new SqlParameter("@commission", decimal.Parse(txtCommissionPercent.Text))
                        });
                }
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