using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using PixelNoel.Properties;

namespace PixelNoel.AppForms
{
    public partial class MyDrawingsForm : Form
    {
        private readonly int _userId;
        private const string ConnectionString = @"Server=.;Database=PixelNoelDB;Trusted_Connection=True;";
        private string _selectedImagePath = "";
        private Bitmap _originalImage;



        public MyDrawingsForm(int userId)
        {
            InitializeComponent();
            this.Icon = Icon.FromHandle(Resources.icon.GetHicon());
            _userId = userId;
            LoadMyWorks();
            SetupConvertControls();
        }

        private void SetupConvertControls()
        {
            if (cmbSize != null)
            {
                cmbSize.Items.Clear();
                cmbSize.Items.Add("32x32");
                cmbSize.Items.Add("48x48");
                cmbSize.Items.Add("64x64");
                cmbSize.SelectedIndex = 0;
            }

            if (cmbColors != null)
            {
                cmbColors.Items.Clear();
                cmbColors.Items.Add("4 цвета");
                cmbColors.Items.Add("8 цветов");
                cmbColors.Items.Add("16 цветов");
                cmbColors.Items.Add("32 цвета");
                cmbColors.SelectedIndex = 1;
            }

            if (btnConvert != null) btnConvert.Enabled = false;
            if (picPreview != null) picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        }


        private void LoadMyWorks()
        {
            if (galleryPanel == null) return;
            galleryPanel.Controls.Clear();

            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    var cmd = new SqlCommand(@"
                        SELECT p.ProjectId, p.Title, p.ProgressPercent, p.UpdatedAt, p.Width, p.PixelData,
                               t.Name as ThemeName
                        FROM Projects p
                        JOIN Themes t ON p.ThemeId = t.ThemeId
                        WHERE p.UserId = @uid
                        ORDER BY p.UpdatedAt DESC", conn);
                    cmd.Parameters.AddWithValue("@uid", _userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var card = CreateWorkCard(
                                Convert.ToInt32(reader["ProjectId"]),
                                reader["Title"]?.ToString() ?? "Без названия",
                                reader["ThemeName"]?.ToString() ?? "",
                                reader["ProgressPercent"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ProgressPercent"]),
                                Convert.ToDateTime(reader["UpdatedAt"]),
                                reader["Width"] != DBNull.Value ? Convert.ToInt32(reader["Width"]) : 32,
                                reader["PixelData"]?.ToString()
                            );
                            galleryPanel.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки работ: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateWorkCard(int projectId, string title, string themeName,
            int progress, DateTime updatedAt, int width, string pixelData)
        {
            var card = new Panel
            {
                Size = new Size(280, 320),
                Margin = new Padding(15),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = projectId
            };

            var pictureBox = new PictureBox
            {
                Size = new Size(278, 200),
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            if (!string.IsNullOrEmpty(pixelData))
            {
                try
                {
                    var preview = CreatePreviewFromPixelData(pixelData, width);
                    pictureBox.Image = preview;
                }
                catch { }
            }

            var lblTitle = new Label
            {
                Text = title.Length > 30 ? title.Substring(0, 30) + "..." : title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(10, 210),
                Size = new Size(260, 30),
                AutoEllipsis = true
            };

            var lblTheme = new Label
            {
                Text = $"📁 {themeName}",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Location = new Point(10, 240),
                AutoSize = true
            };

            var lblProgress = new Label
            {
                Text = $"✅ Завершено: {progress}%",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = progress == 100 ? Color.Green : Color.FromArgb(255, 140, 0),
                Location = new Point(10, 265),
                AutoSize = true
            };

            var lblDate = new Label
            {
                Text = $"🕐 {updatedAt:dd.MM.yyyy}",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray,
                Location = new Point(10, 285),
                AutoSize = true
            };

            var btnContinue = new Guna.UI2.WinForms.Guna2Button
            {
                Text = progress == 100 ? "👁️ Просмотреть" : "✏️ Продолжить",
                Size = new Size(260, 35),
                Location = new Point(10, 275),
                BorderRadius = 10,
                FillColor = progress == 100 ? Color.FromArgb(52, 152, 219) : Color.FromArgb(46, 204, 113),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnContinue.Click += (s, e) => ContinueProject(projectId);

            card.Controls.Add(pictureBox);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblTheme);
            card.Controls.Add(lblProgress);
            card.Controls.Add(lblDate);
            card.Controls.Add(btnContinue);

            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(245, 250, 255);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;

            return card;
        }

        private Bitmap CreatePreviewFromPixelData(string pixelDataJson, int gridSize)
        {
            try
            {
                dynamic data = JsonConvert.DeserializeObject(pixelDataJson);
                var pixels = data.pixels;

                int previewSize = 100;
                var preview = new Bitmap(previewSize, previewSize);

                using (var g = Graphics.FromImage(preview))
                {
                    g.Clear(Color.White);

                    var colorMap = new Dictionary<int, Color>();

                    foreach (var pixel in pixels)
                    {
                        int x = pixel.x;
                        int y = pixel.y;
                        int colorIndex = pixel.colorIndex;

                        int rectSize = previewSize / gridSize;
                        int px = x * rectSize;
                        int py = y * rectSize;

                        int brightness = 100 + (colorIndex * 20);
                        using (var brush = new SolidBrush(Color.FromArgb(brightness, brightness, brightness)))
                        {
                            g.FillRectangle(brush, px, py, rectSize, rectSize);
                        }
                    }
                }

                return preview;
            }
            catch
            {
                return new Bitmap(100, 100);
            }
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                dlg.Title = "Выберите изображение для конвертации";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _selectedImagePath = dlg.FileName;
                        _originalImage = new Bitmap(_selectedImagePath);

                        if (lblFilePath != null)
                            lblFilePath.Text = Path.GetFileName(_selectedImagePath);

                        if (picPreview != null)
                            picPreview.Image = _originalImage;

                        if (btnConvert != null)
                            btnConvert.Enabled = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (_originalImage == null)
            {
                MessageBox.Show("Пожалуйста, сначала выберите изображение.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int gridSize = GetGridSize();
                int colorCount = GetColorCount();

                var conversionResult = ConvertToPixelArtData(_originalImage, gridSize, colorCount);

                SavePixelArtToDatabase(conversionResult, gridSize, colorCount);

                MessageBox.Show($"Изображение успешно сконвертировано!\nРазмер: {gridSize}x{gridSize}\nЦветов: {colorCount}\n\nКаждая клетка имеет свой целевой цвет (цифра на клетке).\nВам нужно раскрасить все клетки в правильные цвета!",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMyWorks();

                _selectedImagePath = "";
                _originalImage = null;
                if (btnConvert != null) btnConvert.Enabled = false;
                if (picPreview != null) picPreview.Image = null;
                if (lblFilePath != null) lblFilePath.Text = "Файл не выбран";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка конвертации: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private (string pixelData, string targetData, List<Color> palette) ConvertToPixelArtData(Image sourceImage, int gridSize, int colorCount)
        {
            var smallBitmap = new Bitmap(gridSize, gridSize);
            using (var g = Graphics.FromImage(smallBitmap))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.SmoothingMode = SmoothingMode.None;
                g.DrawImage(sourceImage, 0, 0, gridSize, gridSize);
            }

            var enhancedBitmap = EnhancePixelArt(smallBitmap);

            var palette = ExtractOptimizedPalette(enhancedBitmap, colorCount);

            var currentPixels = new List<object>();
            var targetPixels = new List<object>();

            for (int y = 0; y < gridSize; y++)
            {
                for (int x = 0; x < gridSize; x++)
                {
                    var color = enhancedBitmap.GetPixel(x, y);
                    int targetColorIndex = FindClosestColorIndex(color, palette);

                    currentPixels.Add(new { x, y, colorIndex = -1 });
                    targetPixels.Add(new { x, y, colorIndex = targetColorIndex });
                }
            }

            enhancedBitmap.Dispose();
            smallBitmap.Dispose();

            var currentDataObj = new { width = gridSize, height = gridSize, pixels = currentPixels };
            var targetDataObj = new { width = gridSize, height = gridSize, pixels = targetPixels };

            return (JsonConvert.SerializeObject(currentDataObj), JsonConvert.SerializeObject(targetDataObj), palette);
        }

        private Bitmap EnhancePixelArt(Bitmap source)
        {
            var result = new Bitmap(source.Width, source.Height);

            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    var color = source.GetPixel(x, y);

                    int r = AdjustContrast(color.R);
                    int g = AdjustContrast(color.G);
                    int b = AdjustContrast(color.B);

                    r = RoundToStep(r, 51);
                    g = RoundToStep(g, 51);
                    b = RoundToStep(b, 51);

                    result.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }

            return result;
        }

        private int AdjustContrast(int value)
        {
            double contrast = 1.3;
            double newValue = ((value / 255.0 - 0.5) * contrast + 0.5) * 255;
            return Math.Max(0, Math.Min(255, (int)newValue));
        }

        private int RoundToStep(int value, int step)
        {
            return (int)Math.Round(value / (double)step) * step;
        }

        private List<Color> ExtractOptimizedPalette(Bitmap bitmap, int maxColors)
        {
            var colorMap = new Dictionary<Color, int>();

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    var color = bitmap.GetPixel(x, y);
                    if (colorMap.ContainsKey(color))
                        colorMap[color]++;
                    else
                        colorMap[color] = 1;
                }
            }

            var palette = colorMap.OrderByDescending(kvp => kvp.Value)
                                  .Take(maxColors)
                                  .Select(kvp => kvp.Key)
                                  .ToList();

            if (palette.Count < maxColors)
            {
                var basicColors = new[]
                {
            Color.Black, Color.White, Color.Red, Color.Green,
            Color.Blue, Color.Yellow, Color.Magenta, Color.Cyan
        };

                foreach (var color in basicColors)
                {
                    if (!palette.Contains(color) && palette.Count < maxColors)
                        palette.Add(color);
                }
            }

            return palette;
        }

        private Bitmap CreatePreviewBitmap((string pixelData, string targetData, List<Color> palette) conversionResult, int gridSize)
        {
            var preview = new Bitmap(200, 200);
            dynamic targetData = JsonConvert.DeserializeObject(conversionResult.targetData);

            using (var g = Graphics.FromImage(preview))
            {
                g.Clear(Color.White);
                int cellSize = 200 / gridSize;

                foreach (var pixel in targetData.pixels)
                {
                    int x = pixel.x;
                    int y = pixel.y;
                    int colorIndex = pixel.colorIndex;

                    if (colorIndex >= 0 && colorIndex < conversionResult.palette.Count)
                    {
                        using (var brush = new SolidBrush(conversionResult.palette[colorIndex]))
                        {
                            g.FillRectangle(brush, x * cellSize, y * cellSize, cellSize, cellSize);
                        }
                    }
                }

                using (var pen = new Pen(Color.Gray, 1))
                {
                    for (int i = 0; i <= gridSize; i++)
                    {
                        g.DrawLine(pen, i * cellSize, 0, i * cellSize, 200);
                        g.DrawLine(pen, 0, i * cellSize, 200, i * cellSize);
                    }
                }
            }

            return preview;
        }


        private List<Color> ExtractDominantColors(Bitmap bitmap, int maxColors)
        {
            var colorCounts = new Dictionary<int, int>();
            const int step = 32;

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Color c = bitmap.GetPixel(x, y);
                    int key = ((c.R / step) << 16) | ((c.G / step) << 8) | (c.B / step);
                    if (colorCounts.ContainsKey(key))
                        colorCounts[key]++;
                    else
                        colorCounts[key] = 1;
                }
            }

            return colorCounts.OrderByDescending(kvp => kvp.Value).Take(maxColors)
                              .Select(kvp =>
                              {
                                  int r = Math.Min(255, ((kvp.Key >> 16) & 0xFF) * step + step / 2);
                                  int g = Math.Min(255, ((kvp.Key >> 8) & 0xFF) * step + step / 2);
                                  int b = Math.Min(255, (kvp.Key & 0xFF) * step + step / 2);
                                  return Color.FromArgb(r, g, b);
                              }).ToList();
        }

        private int FindClosestColorIndex(Color target, List<Color> palette)
        {
            int bestIndex = 0;
            double minDistance = double.MaxValue;
            for (int i = 0; i < palette.Count; i++)
            {
                double dist = Math.Pow(target.R - palette[i].R, 2) +
                              Math.Pow(target.G - palette[i].G, 2) +
                              Math.Pow(target.B - palette[i].B, 2);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    bestIndex = i;
                }
            }
            return bestIndex;
        }

        private void SavePixelArtToDatabase((string pixelData, string targetData, List<Color> palette) conversionResult, int gridSize, int colorCount)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                int customThemeId = GetOrCreateCustomTheme();

                string paletteJson = JsonConvert.SerializeObject(
                    conversionResult.palette.Select(c => $"#{c.R:X2}{c.G:X2}{c.B:X2}")
                );

                var cmd = new SqlCommand(@"
            INSERT INTO Projects (
                UserId, ThemeId, Title, Width, Height, 
                CurrentPaletteColors, PixelData, TargetData, FilePath, 
                CreatedAt, UpdatedAt, ProgressPercent
            ) VALUES (
                @uid, @themeId, @title, @width, @height, 
                @palette, @pixelData, @targetData, @filepath, 
                @created, @updated, @progress
            );
            SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@uid", _userId);
                cmd.Parameters.AddWithValue("@themeId", customThemeId);
                cmd.Parameters.AddWithValue("@title", $"Конвертация {DateTime.Now:yyyy-MM-dd HH:mm}");
                cmd.Parameters.AddWithValue("@width", gridSize);
                cmd.Parameters.AddWithValue("@height", gridSize);
                cmd.Parameters.AddWithValue("@palette", paletteJson);
                cmd.Parameters.AddWithValue("@pixelData", conversionResult.pixelData);
                cmd.Parameters.AddWithValue("@targetData", conversionResult.targetData);
                cmd.Parameters.AddWithValue("@filepath", $"");
                cmd.Parameters.AddWithValue("@created", DateTime.Now);
                cmd.Parameters.AddWithValue("@updated", DateTime.Now);
                cmd.Parameters.AddWithValue("@progress", 0);

                cmd.ExecuteScalar();
            }
        }

        private int GetOrCreateCustomTheme()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                var checkCmd = new SqlCommand("SELECT ThemeId, ImagePath FROM Themes WHERE Name = 'Мои конвертации'", conn);
                using (var reader = checkCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int themeId = reader.GetInt32(0);
                        string imagePath = reader["ImagePath"]?.ToString();

                        string themesDir = Path.Combine(Application.StartupPath, "Data", "Themes");
                        string fullPath = Path.Combine(themesDir, imagePath ?? "");

                        if (string.IsNullOrEmpty(imagePath) || !File.Exists(fullPath))
                        {
                            reader.Close();
                            string newImagePath = CreateThemeImage();

                            var updateCmd = new SqlCommand("UPDATE Themes SET ImagePath = @imagePath WHERE ThemeId = @id", conn);
                            updateCmd.Parameters.AddWithValue("@imagePath", newImagePath);
                            updateCmd.Parameters.AddWithValue("@id", themeId);
                            updateCmd.ExecuteNonQuery();
                        }

                        return themeId;
                    }
                }

                string themeImagePath = CreateThemeImage();

                var insertCmd = new SqlCommand(@"
            INSERT INTO Themes (Name, Description, ImagePath, CreatedAt) 
            VALUES (@name, @description, @imagePath, @created);
            SELECT SCOPE_IDENTITY();", conn);

                insertCmd.Parameters.AddWithValue("@name", "Мои конвертации");
                insertCmd.Parameters.AddWithValue("@description", "Рисунки, созданные из загруженных изображений");
                insertCmd.Parameters.AddWithValue("@imagePath", themeImagePath);
                insertCmd.Parameters.AddWithValue("@created", DateTime.Now);

                return Convert.ToInt32(insertCmd.ExecuteScalar());
            }
        }

        private string CreateThemeImage()
        {
            string themesDir = Path.Combine(Application.StartupPath, "Data", "Themes");
            if (!Directory.Exists(themesDir))
                Directory.CreateDirectory(themesDir);

            string imagePath = "conversion_theme.png";
            string fullPath = Path.Combine(themesDir, imagePath);

            using (var bitmap = new Bitmap(200, 200))
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.FromArgb(52, 152, 219));

                using (var pen = new Pen(Color.White, 4))
                using (var brush = new SolidBrush(Color.White))
                {
                    g.DrawLine(pen, 100, 130, 100, 70);
                    g.DrawLine(pen, 100, 70, 85, 85);
                    g.DrawLine(pen, 100, 70, 115, 85);

                    g.DrawLine(pen, 100, 70, 100, 130);
                    g.DrawLine(pen, 100, 130, 85, 115);
                    g.DrawLine(pen, 100, 130, 115, 115);

                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            int x = 50 + i * 25;
                            int y = 140 + j * 15;
                            g.FillRectangle(brush, x, y, 20, 10);
                        }
                    }
                }

                bitmap.Save(fullPath, ImageFormat.Png);
            }

            return imagePath;
        }

        private int GetGridSize()
        {
            if (cmbSize?.SelectedItem == null) return 32;

            string size = cmbSize.SelectedItem.ToString();
            if (size.Contains("32")) return 32;
            if (size.Contains("48")) return 48;
            if (size.Contains("64")) return 64;
            return 32;
        }

        private int GetColorCount()
        {
            if (cmbColors?.SelectedItem == null) return 8;

            string colors = cmbColors.SelectedItem.ToString();
            if (colors.Contains("4")) return 4;
            if (colors.Contains("8")) return 8;
            if (colors.Contains("16")) return 16;
            if (colors.Contains("32")) return 32;
            return 8;
        }

        private void ContinueProject(int projectId)
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    var cmd = new SqlCommand(@"
                SELECT p.ThemeId, p.PixelData, p.TargetData, p.CurrentPaletteColors, p.Width, p.Height, p.ProgressPercent,
                       t.Name as ThemeName
                FROM Projects p
                JOIN Themes t ON p.ThemeId = t.ThemeId
                WHERE p.ProjectId = @pid", conn);
                    cmd.Parameters.AddWithValue("@pid", projectId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int themeId = Convert.ToInt32(reader["ThemeId"]);
                            string currentPixelData = reader["PixelData"]?.ToString() ?? "";
                            string targetPixelData = reader["TargetData"]?.ToString() ?? "";
                            string paletteJson = reader["CurrentPaletteColors"]?.ToString() ?? "";
                            string actualThemeName = reader["ThemeName"]?.ToString() ?? "";
                            int width = reader["Width"] != DBNull.Value ? Convert.ToInt32(reader["Width"]) : 32;
                            int progress = reader["ProgressPercent"] != DBNull.Value ? Convert.ToInt32(reader["ProgressPercent"]) : 0;

                            var editorForm = new EditorForm(_userId, themeId, actualThemeName);

                            if (!string.IsNullOrEmpty(currentPixelData) && !string.IsNullOrEmpty(targetPixelData) && !string.IsNullOrEmpty(paletteJson))
                            {
                                editorForm.LoadProjectDataFromConversion(currentPixelData, targetPixelData, paletteJson, width, progress);
                            }

                            this.Hide();
                            editorForm.ShowDialog();
                            this.Show();

                            LoadMyWorks();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия проекта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateDefaultThemeImage(string filePath)
        {
            try
            {
                using (var bitmap = new Bitmap(200, 200))
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.FromArgb(100, 100, 100));
                    using (var font = new Font("Arial", 12))
                    using (var brush = new SolidBrush(Color.White))
                    {
                        g.DrawString("No Image", font, brush, 50, 90);
                    }
                    bitmap.Save(filePath, ImageFormat.Png);
                }
            }
            catch
            {
                File.WriteAllBytes(filePath, new byte[0]);
            }
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}