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

namespace PixelNoel.AppForms
{
    public partial class LoginForm : Form
    {
        private const string ConnectionString =
        @"Server=.;Database=PixelNoelDB;Trusted_Connection=True;";

        public LoginForm()
        {
            InitializeComponent();

            lnkNewUser.MouseEnter += lnkNewUser_MouseEnter;
            lnkNewUser.MouseLeave += lnkNewUser_MouseLeave;
        }
        private void lnkNewUser_MouseEnter(object sender, EventArgs e)
        {
            lnkNewUser.ForeColor = Color.FromArgb(255, 41, 128, 185);
        }
        private void lnkNewUser_MouseLeave(object sender, EventArgs e)
        {
            lnkNewUser.ForeColor = Color.FromArgb(255, 52, 152, 219);
        }

        public int CurrentUserId { get; private set; }
        public string CurrentUserName { get; private set; }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private async void LoginForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "";
            foreach (char c in "Pixel.Noel")
            {
                lblTitle.Text += c;
                await Task.Delay(50);
            }

        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();


            if (email == "Ваш email (Gmail)" || !email.Contains("@gmail.com"))
            {
                MessageBox.Show("Введите корректный Gmail!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(ConnectionString);
                await conn.OpenAsync();


                var cmd = new SqlCommand(
                    "SELECT UserId, DisplayName FROM Users WHERE Email = @email", conn);
                cmd.Parameters.AddWithValue("@email", email);

                var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {

                    CurrentUserId = Convert.ToInt32(reader["UserId"]);
                    CurrentUserName = reader["DisplayName"]?.ToString() ?? "Пользователь";

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {

                    reader.Close();

                    var result = MessageBox.Show(
                        $"Аккаунт с email '{email}' не найден.\n\nХотите зарегистрироваться?",
                        "Аккаунт не найден",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {

                        using (var regForm = new RegistrationForm())
                        {

                            regForm.PreFillEmail(email);

                            if (regForm.ShowDialog() == DialogResult.OK)
                            {

                                CurrentUserId = regForm.NewUserId;
                                CurrentUserName = regForm.NewUserName;
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkNewUser_Click(object sender, EventArgs e)
        {
            Task.Delay(100).ContinueWith(_ =>
            {
                this.Invoke(new Action(() =>
                {
                    btnLogin.Size = new Size(390, 48);
                    btnLogin.Location = new Point(100, 228);
                }));
            });

            using (var regForm = new RegistrationForm())
            {
                if (regForm.ShowDialog() == DialogResult.OK)
                {
                    CurrentUserId = regForm.NewUserId;
                    CurrentUserName = regForm.NewUserName;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 300,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, AutoSize = true };
            TextBox textBox = new TextBox() { Left = 20, Top = 45, Width = 240 };
            Button confirmation = new Button() { Text = "OK", Left = 200, Width = 60, Top = 80 };
            confirmation.Click += (s, e) => prompt.Close();
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;
            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }
    }
}
