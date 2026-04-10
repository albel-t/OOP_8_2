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
    public partial class ProductForm : Form
    {
        private DatabaseHelper dbHelper;
        private int? productId;
        private TextBox txtName, txtType, txtMaterial, txtWeight, txtPrice, txtDescription;

        public ProductForm(DatabaseHelper helper, int? id = null)
        {
            dbHelper = helper;  // ВАЖНО!
            InitializeComponent();
            productId = id;
            if (id.HasValue)
                LoadProduct();
        }

        private void InitializeComponent()
        {
            this.Text = productId.HasValue ? "Редактирование товара" : "Новый товар";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int spacing = 35;

            // Название
            var lblName = new Label { Text = "Название:*", Location = new Point(20, y), Size = new Size(100, 25) };
            txtName = new TextBox { Location = new Point(130, y), Width = 270 };
            y += spacing;

            // Тип
            var lblType = new Label { Text = "Тип:", Location = new Point(20, y), Size = new Size(100, 25) };
            txtType = new TextBox { Location = new Point(130, y), Width = 270 };
            y += spacing;

            // Материал
            var lblMaterial = new Label { Text = "Материал:", Location = new Point(20, y), Size = new Size(100, 25) };
            txtMaterial = new TextBox { Location = new Point(130, y), Width = 270 };
            y += spacing;

            // Вес
            var lblWeight = new Label { Text = "Вес (г):", Location = new Point(20, y), Size = new Size(100, 25) };
            txtWeight = new TextBox { Location = new Point(130, y), Width = 270 };
            y += spacing;

            // Цена
            var lblPrice = new Label { Text = "Цена (руб):*", Location = new Point(20, y), Size = new Size(100, 25) };
            txtPrice = new TextBox { Location = new Point(130, y), Width = 270 };
            y += spacing;

            // Описание
            var lblDescription = new Label { Text = "Описание:", Location = new Point(20, y), Size = new Size(100, 25) };
            txtDescription = new TextBox { Location = new Point(130, y), Width = 270, Height = 80, Multiline = true };
            y += spacing + 50;

            var btnSave = new Button { Text = "Сохранить", Location = new Point(130, y), Size = new Size(100, 35) };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(240, y), Size = new Size(100, 35) };

            btnSave.Click += (s, e) => SaveProduct();
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblName, txtName, lblType, txtType, lblMaterial, txtMaterial,
                lblWeight, txtWeight, lblPrice, txtPrice, lblDescription, txtDescription, btnSave, btnCancel });
        }

        private void LoadProduct()
        {
            DataTable dt = dbHelper.ExecuteQuery("SELECT * FROM Products WHERE ProductID = @id",
                new[] { new SqlParameter("@id", productId) });
            if (dt.Rows.Count > 0)
            {
                txtName.Text = dt.Rows[0]["ProductName"].ToString();
                txtType.Text = dt.Rows[0]["ProductType"].ToString();
                txtMaterial.Text = dt.Rows[0]["Material"].ToString();
                txtWeight.Text = dt.Rows[0]["Weight"].ToString();
                txtPrice.Text = dt.Rows[0]["Price"].ToString();
                txtDescription.Text = dt.Rows[0]["Description"].ToString();
            }
        }

        private void SaveProduct()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполните обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (productId.HasValue)
                {
                    dbHelper.ExecuteNonQuery(@"UPDATE Products SET ProductName=@name, ProductType=@type, 
                        Material=@material, Weight=@weight, Price=@price, Description=@desc WHERE ProductID=@id",
                        new[] {
                            new SqlParameter("@name", txtName.Text),
                            new SqlParameter("@type", txtType.Text),
                            new SqlParameter("@material", txtMaterial.Text),
                            new SqlParameter("@weight", decimal.TryParse(txtWeight.Text, out decimal w) ? w : 0),
                            new SqlParameter("@price", decimal.Parse(txtPrice.Text)),
                            new SqlParameter("@desc", txtDescription.Text),
                            new SqlParameter("@id", productId)
                        });
                }
                else
                {
                    dbHelper.ExecuteNonQuery(@"INSERT INTO Products (ProductName, ProductType, Material, Weight, Price, Description) 
                        VALUES (@name, @type, @material, @weight, @price, @desc)",
                        new[] {
                            new SqlParameter("@name", txtName.Text),
                            new SqlParameter("@type", txtType.Text),
                            new SqlParameter("@material", txtMaterial.Text),
                            new SqlParameter("@weight", decimal.TryParse(txtWeight.Text, out decimal w) ? w : 0),
                            new SqlParameter("@price", decimal.Parse(txtPrice.Text)),
                            new SqlParameter("@desc", txtDescription.Text)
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