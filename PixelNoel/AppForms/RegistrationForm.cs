using Guna.UI2.WinForms;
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
using System.Xml.Linq;

namespace PixelNoel.AppForms
{
    public partial class RegistrationForm : Form
    {
        public int NewUserId { get; private set; }
        public string NewUserName { get; private set; }
        private const string ConnectionString =
            @"Server=.;Database=PixelNoelDB;Trusted_Connection=True;";

        public RegistrationForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            btnRegister.MouseEnter += (s, e) =>
                btnRegister.FillColor = Color.FromArgb(255, 33, 150, 243);
            btnRegister.MouseLeave += (s, e) =>
                btnRegister.FillColor = Color.FromArgb(255, 66, 133, 244);


            txtEmail.Enter += (s, e) =>
            {
                if (txtEmail.Text == "Ваш email (Gmail)")
                {
                    txtEmail.Text = "";
                    txtEmail.ForeColor = Color.Black;
                }
            };
            txtEmail.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    txtEmail.Text = "Ваш email (Gmail)";
                    txtEmail.ForeColor = Color.Gray;
                }
            };

            txtName.Enter += (s, e) =>
            {
                if (txtName.Text == "Ваше имя")
                {
                    txtName.Text = "";
                    txtName.ForeColor = Color.Black;
                }
            };
            txtName.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    txtName.Text = "Ваше имя";
                    txtName.ForeColor = Color.Gray;
                }
            };

            lnkLogin.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string name = txtName.Text.Trim();

            if (email == "Ваш email (Gmail)" || !email.Contains("@gmail.com"))
            {
                MessageBox.Show("Введите корректный Gmail!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (name == "Ваше имя" || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите имя!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(ConnectionString);
                conn.Open();

                var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Email = @email", conn);
                cmd.Parameters.AddWithValue("@email", email);

                int count = (int)cmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Этот email уже используется!", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                cmd = new SqlCommand(
                    @"INSERT INTO Users (Email, DisplayName, Theme, GridVisible, ShowPaletteHints)
                      VALUES (@email, @name, 'Pixel', 1, 1);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@name", name);

                NewUserId = (int)cmd.ExecuteScalar();
                NewUserName = name;

                MessageBox.Show("Аккаунт создан! Добро пожаловать в Pixel.Noel ❤️",
                                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void PreFillEmail(string email)
        {
            var txtEmail = this.Controls.Find("txtEmail", true)[0] as Guna2TextBox;
            if (txtEmail != null)
            {
                txtEmail.Text = email;
                txtEmail.ForeColor = Color.Black;
            }
        }
    }
}


