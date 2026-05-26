using Guna.UI2.WinForms;
using PixelNoel.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PixelNoel.AppForms
{
    public partial class MainForm : Form
    {

        private readonly int _userId;
        private readonly string _userName;
        private const string ConnectionString =
            @"Server=.;Database=PixelNoelDB;Trusted_Connection=True;";

        public MainForm(int userId, string userName)
        {
            InitializeComponent();
            this.Icon = Icon.FromHandle(Resources.icon.GetHicon());
            _userId = userId;
            _userName = userName;
            SetupUI();
            LoadThemes();
        }

        private void SetupUI()
        {
            this.Text = $"Pixel.Noel — Добро пожаловать, {_userName}!";


            var txtSearch = this.Controls.Find("txtSearch", true)[0] as Guna2TextBox;
            var cmbSort = this.Controls.Find("cmbSort", true)[0] as Guna2ComboBox;
            var btnRefresh = this.Controls.Find("btnRefresh", true)[0] as Guna2Button;
            var btnMyDrawings = this.Controls.Find("btnMyDrawings", true)[0] as Guna2Button;
            var btnLogout = this.Controls.Find("btnLogout", true)[0] as Guna2Button;

            cmbSort.Items.Clear();
            cmbSort.Items.Add("По дате (сначала новые)");
            cmbSort.Items.Add("По имени (А-Я)");
            cmbSort.Items.Add("По имени (Я-А)");
            cmbSort.SelectedIndex = 0;

            txtSearch.TextChanged += (s, e) => FilterThemes();

            cmbSort.SelectedIndexChanged += (s, e) => LoadThemes();

            btnRefresh.Click += (s, e) => LoadThemes();

            btnMyDrawings.Click += (s, e) =>
            {
                using (var myDrawingsForm = new MyDrawingsForm(_userId))
                {
                    myDrawingsForm.ShowDialog();

                    LoadThemes();
                }
            };

            topPanel.Controls.Add(btnMyDrawings);


            btnLogout.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };
        }

        private void LoadThemes(string sortMode = null)
        {
            var panel = this.Controls.Find("panelThemes", true)[0] as FlowLayoutPanel;
            panel.Controls.Clear();

            if (sortMode == null)
            {
                var cmbSort = this.Controls.Find("cmbSort", true)[0] as Guna2ComboBox;
                sortMode = cmbSort?.SelectedItem?.ToString() ?? "По дате (сначала новые)";
            }

            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    string query = @"SELECT ThemeId, Name, Description, ImagePath, CreatedAt,
                            (SELECT COUNT(*) FROM Projects WHERE Projects.ThemeId = Themes.ThemeId) as ProjectCount
                     FROM Themes";

                    switch (sortMode)
                    {
                        case "По имени (А-Я)":
                            query += " ORDER BY Name ASC";
                            break;
                        case "По имени (Я-А)":
                            query += " ORDER BY Name DESC";
                            break;
                        default:
                            query += " ORDER BY CreatedAt DESC";
                            break;
                    }

                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var themeId = (int)reader["ThemeId"];
                            var name = reader["Name"].ToString();
                            var description = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString();
                            var imagePath = reader["ImagePath"].ToString();
                            var projectCount = reader["ProjectCount"] == DBNull.Value ? 0 : (int)reader["ProjectCount"];

                            var card = CreateThemeCard(themeId, name, description, imagePath, projectCount);
                            panel.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тем: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateThemeCard(int themeId, string name, string description,
     string imagePath, int projectCount)
        {
            var card = new Panel
            {
                Size = new Size(220, 280),
                Margin = new Padding(15),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            var pictureBox = new PictureBox
            {
                Size = new Size(218, 180),
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None
            };

            string baseDir = Path.Combine(Application.StartupPath, "Data", "Themes");
            string fullPath = Path.Combine(baseDir, imagePath);

            if (File.Exists(fullPath))
            {
                try
                {
                    using (var originalImage = Image.FromFile(fullPath))
                    {

                        var thumbnail = new Bitmap(218, 180);
                        using (var g = Graphics.FromImage(thumbnail))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.DrawImage(originalImage, 0, 0, 218, 180);
                        }
                        pictureBox.Image = thumbnail;
                    }
                }
                catch (OutOfMemoryException)
                {
                    pictureBox.BackColor = Color.FromArgb(255, 230, 240, 250);
                    pictureBox.Image = null;
                }
                catch (Exception)
                {
                    pictureBox.BackColor = Color.FromArgb(255, 230, 240, 250);
                    pictureBox.Image = null;
                }
            }
            else
            {
                pictureBox.BackColor = Color.FromArgb(255, 230, 240, 250);
            }

            var lblName = new Label
            {
                Name = "lblName",
                Text = name,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 44, 62, 80),
                Size = new Size(200, 30),
                Location = new Point(10, 185),
                AutoEllipsis = true
            };

            var lblDesc = new Label
            {
                Text = description.Length > 40 ? description.Substring(0, 40) + "..." : description,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Size = new Size(200, 30),
                Location = new Point(10, 215),
                AutoEllipsis = true
            };

            var btnStart = new Guna2Button
            {
                Text = "🎨 Начать",
                Size = new Size(200, 35),
                Location = new Point(10, 245),
                BorderRadius = 10,
                FillColor = Color.FromArgb(255, 46, 204, 113),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnStart.Click += (s, e) => OpenEditor(themeId, name);

            card.Controls.Add(pictureBox);
            card.Controls.Add(lblName);
            card.Controls.Add(lblDesc);
            card.Controls.Add(btnStart);

            card.Disposed += (s, e) =>
            {
                if (pictureBox.Image != null)
                {
                    pictureBox.Image.Dispose();
                    pictureBox.Image = null;
                }
            };

            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(255, 245, 250, 255);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;

            return card;
        }


        private void OpenEditor(int themeId, string themeName)
        {
            try
            {

                var editorForm = new EditorForm(_userId, themeId, themeName);


                if (editorForm.ShowDialog() == DialogResult.OK)
                {

                    MessageBox.Show("Работа сохранена!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);


                    LoadThemes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия редактора: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void FilterThemes()
        {
            var txtSearch = this.Controls.Find("txtSearch", true)[0] as Guna2TextBox;
            var panel = this.Controls.Find("panelThemes", true)[0] as FlowLayoutPanel;

            if (panel == null || txtSearch == null) return;

            string searchText = txtSearch.Text.Trim().ToLower();


            if (string.IsNullOrEmpty(searchText))
            {
                foreach (Control card in panel.Controls)
                {
                    card.Visible = true;
                }
                return;
            }

            foreach (Control card in panel.Controls)
            {
                if (card is Panel themeCard)
                {

                    var lblName = themeCard.Controls.Find("lblName", true).FirstOrDefault() as Label;
                    if (lblName != null)
                    {
                        bool matches = lblName.Text.ToLower().Contains(searchText);
                        card.Visible = matches;
                    }
                    else
                    {
                        card.Visible = false;
                    }
                }
            }
        }


        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            var cmbSort = this.Controls.Find("cmbSort", true)[0] as Guna2ComboBox;
            if (cmbSort != null && cmbSort.SelectedItem != null)
            {
                LoadThemes(cmbSort.SelectedItem.ToString());
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterThemes();
        }
    }
}