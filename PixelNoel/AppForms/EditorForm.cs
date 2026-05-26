using Guna.UI2.WinForms;
using Newtonsoft.Json;
using PixelNoel.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PixelNoel.AppForms
{
    public partial class EditorForm : Form
    {
        private readonly int _userId;
        private readonly int _themeId;
        private readonly string _themeName;
        private const string ConnectionString = @"Server=.;Database=PixelNoelDB;Trusted_Connection=True;";

        private List<Color> _palette = new List<Color>();
        private int[,] _targetMap;
        private int[,] _currentMap;

        private Bitmap _canvasBitmap;
        private PictureBox _pbCanvas;

        private int _gridSize = 48;
        private int _cellSize = 14;
        private int _activeColorIndex = 0;
        private bool _isEraser = false;
        private bool _isStrictMode = true;

        private Point _lastMousePosition;
        private bool _isPanning = false;

        public EditorForm(int userId, int themeId, string themeName)
        {
            InitializeComponent();
            this.Icon = Icon.FromHandle(Resources.icon.GetHicon());
            _userId = userId;
            _themeId = themeId;
            _themeName = themeName;

            this.Text = $"Раскраска: {_themeName}";
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.FormBorderStyle = FormBorderStyle.None;

            LoadThemeData();
            SetupUI();
            RenderCanvas();
        }


        private void LoadThemeData()
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    var cmd = new SqlCommand("SELECT ImagePath FROM Themes WHERE ThemeId = @id", conn);
                    cmd.Parameters.AddWithValue("@id", _themeId);
                    string imagePath = cmd.ExecuteScalar()?.ToString();

                    if (string.IsNullOrEmpty(imagePath))
                    {
                        MessageBox.Show("Путь к картинке темы не найден!", "Ошибка");
                        this.Close();
                        return;
                    }


                    string themesDir = Path.Combine(Application.StartupPath, "Data", "Themes");
                    string fullPath = Path.Combine(themesDir, imagePath);

                    if (!File.Exists(fullPath))
                    {
                        MessageBox.Show($"Файл картинки не найден:\n{fullPath}", "Ошибка");
                        this.Close();
                        return;
                    }

                    using (var originalImage = Image.FromFile(fullPath))
                    using (var bmp = new Bitmap(originalImage, new Size(_gridSize, _gridSize)))
                    {
                        _palette = ExtractDominantColors(bmp, 8);

                        string jsonPalette = JsonConvert.SerializeObject(_palette.Select(c => $"#{c.R:X2}{c.G:X2}{c.B:X2}"));
                        var updateCmd = new SqlCommand("UPDATE Themes SET BasePaletteColors = @json WHERE ThemeId = @id", conn);
                        updateCmd.Parameters.AddWithValue("@json", jsonPalette);
                        updateCmd.Parameters.AddWithValue("@id", _themeId);
                        updateCmd.ExecuteNonQuery();

                        _targetMap = new int[_gridSize, _gridSize];
                        _currentMap = new int[_gridSize, _gridSize];

                        for (int y = 0; y < _gridSize; y++)
                        {
                            for (int x = 0; x < _gridSize; x++)
                            {
                                Color pixelColor = bmp.GetPixel(x, y);
                                _targetMap[x, y] = FindClosestColorIndex(pixelColor, _palette);
                                _currentMap[x, y] = -1;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки темы: {ex.Message}", "Ошибка");
                this.Close();
            }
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

        private List<Color> ExtractDominantColors(Bitmap bmp, int maxColors)
        {
            var colorCounts = new Dictionary<int, int>();
            const int step = 32;

            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    Color c = bmp.GetPixel(x, y);
                    int key = ((c.R / step) << 16) | ((c.G / step) << 8) | (c.B / step);
                    if (colorCounts.ContainsKey(key))
                        colorCounts[key]++;
                    else
                        colorCounts[key] = 1;
                }
            }

            var colors = colorCounts.OrderByDescending(kvp => kvp.Value).Take(maxColors)
                                  .Select(kvp =>
                                  {
                                      int r = Math.Min(255, ((kvp.Key >> 16) & 0xFF) * step + step / 2);
                                      int g = Math.Min(255, ((kvp.Key >> 8) & 0xFF) * step + step / 2);
                                      int b = Math.Min(255, (kvp.Key & 0xFF) * step + step / 2);
                                      return Color.FromArgb(r, g, b);
                                  }).ToList();

            var basicColors = new[] { Color.Black, Color.White, Color.Red, Color.Green, Color.Blue, Color.Yellow };
            foreach (var color in basicColors)
            {
                if (colors.Count < maxColors && !colors.Contains(color))
                    colors.Add(color);
            }

            return colors;
        }

        private void GeneratePixelMap(string imagePath)
        {
            var img = Image.FromFile(imagePath);
            var bmp = new Bitmap(img, new Size(_gridSize, _gridSize));

            for (int y = 0; y < _gridSize; y++)
            {
                for (int x = 0; x < _gridSize; x++)
                {
                    Color pixelColor = bmp.GetPixel(x, y);
                    _targetMap[x, y] = FindClosestColorIndex(pixelColor);
                    _currentMap[x, y] = -1;
                }
            }
        }

        private int FindClosestColorIndex(Color target)
        {
            int bestIndex = 0;
            double minDistance = double.MaxValue;
            for (int i = 0; i < _palette.Count; i++)
            {
                double dist = Math.Pow(target.R - _palette[i].R, 2) +
                              Math.Pow(target.G - _palette[i].G, 2) +
                              Math.Pow(target.B - _palette[i].B, 2);
                if (dist < minDistance) { minDistance = dist; bestIndex = i; }
            }
            return bestIndex;
        }

        private void SetupUI()
        {
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            var lblTitle = new Label { Text = _themeName, Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };

            var chkStrict = new CheckBox { Text = "🔒 Строгий режим (только верный цвет)", Checked = true, Location = new Point(300, 20), AutoSize = true };
            chkStrict.CheckedChanged += (s, e) => _isStrictMode = chkStrict.Checked;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(chkStrict);

            var btnPreview = new Guna2Button
            {
                Text = "👁️ Preview",
                Size = new Size(120, 40),
                Location = new Point(550, 10),
                BorderRadius = 10,
                FillColor = Color.FromArgb(52, 152, 219),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnPreview.Click += (s, e) => ShowPreview();
            topPanel.Controls.Add(btnPreview);

            var btnSave = new Guna2Button
            {
                Text = "💾 Save",
                Size = new Size(120, 40),
                Location = new Point(btnPreview.Right + 10, 10),
                BorderRadius = 10,
                FillColor = Color.FromArgb(46, 204, 113),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;
            topPanel.Controls.Add(btnSave);

            var btnExit = new Guna2Button
            {
                Text = "🚪 Выход",
                Size = new Size(100, 40),
                Location = new Point(btnSave.Right + 10, 10),
                BorderRadius = 10,
                FillColor = Color.FromArgb(231, 76, 60),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnExit.Click += (s, e) =>
            {
                if (MessageBox.Show("Выйти из редактора? Все несохраненные изменения будут потеряны!",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                }
            };
            topPanel.Controls.Add(btnExit);

            this.Controls.Add(topPanel);

            var toolsPanel = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 70, BackColor = Color.White, FlowDirection = FlowDirection.TopDown, Padding = new Padding(5) };

            toolsPanel.Controls.Add(CreateToolButton("➕", "Zoom In", (s, e) => { _cellSize += 2; RenderCanvas(); CenterCanvas(); }));
            toolsPanel.Controls.Add(CreateToolButton("➖", "Zoom Out", (s, e) => { if (_cellSize > 5) _cellSize -= 2; RenderCanvas(); CenterCanvas(); }));
            toolsPanel.Controls.Add(CreateToolButton("✏️", "Карандаш", (s, e) => { _isEraser = false; }));
            toolsPanel.Controls.Add(CreateToolButton("🧽", "Ластик", (s, e) => { _isEraser = true; }));
            toolsPanel.Controls.Add(CreateToolButton("🗑️", "Очистить всё", (s, e) => {
                if (MessageBox.Show("Очистить весь холст?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    for (int x = 0; x < _gridSize; x++) for (int y = 0; y < _gridSize; y++) _currentMap[x, y] = -1;
                    RenderCanvas();
                }
            }));

            this.Controls.Add(toolsPanel);

            var palettePanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 90, BackColor = Color.White, Padding = new Padding(10) };
            for (int i = 0; i < _palette.Count; i++)
            {
                int index = i;
                var btn = new Button
                {
                    Size = new Size(60, 60),
                    BackColor = _palette[i],
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(5),
                    Font = new Font("Arial", 14, FontStyle.Bold),
                    ForeColor = IsLightColor(_palette[i]) ? Color.Black : Color.White,
                    Text = (i + 1).ToString()
                };
                btn.FlatAppearance.BorderSize = (i == _activeColorIndex) ? 4 : 1;
                btn.FlatAppearance.BorderColor = (i == _activeColorIndex) ? Color.Black : Color.Gray;
                btn.Click += (s, e) => { _activeColorIndex = index; _isEraser = false; UpdatePaletteUI(palettePanel); };
                palettePanel.Controls.Add(btn);
            }
            this.Controls.Add(palettePanel);

            var centerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            _pbCanvas = new PictureBox
            {
                BackColor = Color.White,
                Cursor = Cursors.Cross
            };

            _pbCanvas.MouseDown += PbCanvas_MouseDown;
            _pbCanvas.MouseMove += PbCanvas_MouseMove;
            _pbCanvas.MouseUp += PbCanvas_MouseUp;

            centerPanel.Controls.Add(_pbCanvas);
            this.Controls.Add(centerPanel);

            this.Resize += (s, e) => CenterCanvas();
            this.Shown += (s, e) => CenterCanvas();
        }

        private void CenterCanvas()
        {
            if (_pbCanvas == null || _pbCanvas.Parent == null) return;

            var panel = _pbCanvas.Parent as Panel;
            if (panel == null) return;

            int width = _gridSize * _cellSize;
            int height = _gridSize * _cellSize;

            _pbCanvas.Size = new Size(width, height);

            int x = (panel.Width - width) / 2;
            int y = (panel.Height - height) / 2;

            if (width > panel.Width || height > panel.Height)
            {
                panel.AutoScrollMinSize = new Size(width, height);
                panel.AutoScrollPosition = new Point((width - panel.Width) / 2, (height - panel.Height) / 2);
                _pbCanvas.Location = new Point(0, 0);
            }
            else
            {
                panel.AutoScrollMinSize = new Size(0, 0);
                _pbCanvas.Location = new Point(Math.Max(0, x), Math.Max(0, y));
            }
        }

        private void ResizeCanvas()
        {
            if (_pbCanvas != null && _pbCanvas.Parent is Panel panel)
            {
                int width = _gridSize * _cellSize;
                int height = _gridSize * _cellSize;
                _pbCanvas.Size = new Size(width, height);

                if (width < panel.Width)
                    _pbCanvas.Left = (panel.Width - width) / 2;
                if (height < panel.Height)
                    _pbCanvas.Top = (panel.Height - height) / 2;
            }
        }

        private Button CreateToolButton(string icon, string tooltip, EventHandler click)
        {
            var btn = new Button { Size = new Size(50, 50), Text = icon, Font = new Font("Segoe UI", 18F), FlatStyle = FlatStyle.Flat, Margin = new Padding(2), BackColor = Color.White };
            btn.Click += click;
            var tt = new ToolTip();
            tt.SetToolTip(btn, tooltip);
            return btn;
        }

        private void UpdatePaletteUI(FlowLayoutPanel panel)
        {
            foreach (Control c in panel.Controls)
            {
                if (c is Button b)
                {
                    int idx = int.Parse(b.Text) - 1;
                    b.FlatAppearance.BorderSize = (idx == _activeColorIndex) ? 4 : 1;
                    b.FlatAppearance.BorderColor = (idx == _activeColorIndex) ? Color.Black : Color.Gray;
                }
            }
        }

        private bool _isDrawing = false;

        private void RenderCanvas()
        {
            int width = _gridSize * _cellSize;
            int height = _gridSize * _cellSize;

            if (_canvasBitmap != null)
                _canvasBitmap.Dispose();

            _canvasBitmap = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(_canvasBitmap))
            {
                g.Clear(Color.White);
                using (var font = new Font("Arial", _cellSize * 0.65f, FontStyle.Bold))
                using (var penGrid = new Pen(Color.LightGray, 1))
                {
                    for (int y = 0; y < _gridSize; y++)
                    {
                        for (int x = 0; x < _gridSize; x++)
                        {
                            int targetIdx = _targetMap[x, y];
                            int currentIdx = _currentMap[x, y];
                            int px = x * _cellSize;
                            int py = y * _cellSize;


                            if (currentIdx != -1)
                            {
                                bool isWrong = currentIdx != targetIdx;
                                Color fill = isWrong ? Color.FromArgb(180, 255, 80, 80) : _palette[currentIdx];
                                using (var brush = new SolidBrush(fill))
                                    g.FillRectangle(brush, px, py, _cellSize, _cellSize);
                            }
                            else
                            {
                                g.FillRectangle(Brushes.White, px, py, _cellSize, _cellSize);
                            }

                            g.DrawRectangle(penGrid, px, py, _cellSize, _cellSize);

                            if (currentIdx == -1 || currentIdx != targetIdx)
                            {
                                string num = (targetIdx + 1).ToString();
                                var sz = g.MeasureString(num, font);
                                Color textColor = (currentIdx != -1 && currentIdx != targetIdx) ? Color.White : Color.Gray;
                                using (var brush = new SolidBrush(textColor))
                                    g.DrawString(num, font, brush, px + (_cellSize - sz.Width) / 2, py + (_cellSize - sz.Height) / 2);
                            }
                        }
                    }
                }
            }

            _pbCanvas.Image = _canvasBitmap;
            _pbCanvas.Size = new Size(width, height);

            CenterCanvas();
        }
        private void PbCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                _isPanning = true;
                _lastMousePosition = e.Location;
                _pbCanvas.Cursor = Cursors.SizeAll;
            }
            else if (e.Button == MouseButtons.Left)
            {
                _isDrawing = true;
                ProcessClick(e.Location);
            }
        }

        private void PbCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isPanning)
            {
                var panel = _pbCanvas.Parent as Panel;
                if (panel != null)
                {
                    int dx = e.X - _lastMousePosition.X;
                    int dy = e.Y - _lastMousePosition.Y;

                    panel.AutoScrollPosition = new Point(
                        -panel.AutoScrollPosition.X - dx,
                        -panel.AutoScrollPosition.Y - dy
                    );

                    _lastMousePosition = e.Location;
                }
            }
            else if (_isDrawing && e.Button == MouseButtons.Left)
            {

                ProcessClick(e.Location);
            }
        }

        private void PbCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                _isPanning = false;
                _pbCanvas.Cursor = Cursors.Cross;
            }
            else if (e.Button == MouseButtons.Left)
            {
                _isDrawing = false;
            }
        }

        private void ProcessClick(Point location)
        {
            int x = location.X / _cellSize;
            int y = location.Y / _cellSize;

            if (x >= 0 && x < _gridSize && y >= 0 && y < _gridSize)
            {
                int targetIdx = _targetMap[x, y];

                if (_isEraser)
                {
                    _currentMap[x, y] = -1;
                }
                else if (_isStrictMode)
                {
                    if (_activeColorIndex == targetIdx)
                        _currentMap[x, y] = targetIdx;

                }
                else
                {
                    _currentMap[x, y] = _activeColorIndex;
                }

                RenderCanvas();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var pixelsData = new System.Text.StringBuilder();
                pixelsData.Append("{\"width\":").Append(_gridSize)
                          .Append(",\"height\":").Append(_gridSize)
                          .Append(",\"pixels\":[");

                bool first = true;
                for (int y = 0; y < _gridSize; y++)
                {
                    for (int x = 0; x < _gridSize; x++)
                    {
                        if (_currentMap[x, y] != -1)
                        {
                            if (!first) pixelsData.Append(",");
                            pixelsData.Append("{\"x\":").Append(x)
                                      .Append(",\"y\":").Append(y)
                                      .Append(",\"colorIndex\":").Append(_currentMap[x, y])
                                      .Append("}");
                            first = false;
                        }
                    }
                }
                pixelsData.Append("]}");

                var targetData = new System.Text.StringBuilder();
                targetData.Append("{\"width\":").Append(_gridSize)
                          .Append(",\"height\":").Append(_gridSize)
                          .Append(",\"pixels\":[");

                bool firstTarget = true;
                for (int y = 0; y < _gridSize; y++)
                {
                    for (int x = 0; x < _gridSize; x++)
                    {
                        if (!firstTarget) targetData.Append(",");
                        targetData.Append("{\"x\":").Append(x)
                                  .Append(",\"y\":").Append(y)
                                  .Append(",\"colorIndex\":").Append(_targetMap[x, y])
                                  .Append("}");
                        firstTarget = false;
                    }
                }
                targetData.Append("]}");

                int progressPercent = GetProgressPercent();

                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    var checkCmd = new SqlCommand(
                        "SELECT ProjectId FROM Projects WHERE UserId = @uid AND ThemeId = @tid", conn);
                    checkCmd.Parameters.AddWithValue("@uid", _userId);
                    checkCmd.Parameters.AddWithValue("@tid", _themeId);

                    var existingId = checkCmd.ExecuteScalar();

                    if (existingId != null)
                    {
                        var cmd = new SqlCommand(@"
                    UPDATE Projects 
                    SET PixelData = @pixels,
                        TargetData = @targetData,
                        CurrentPaletteColors = @palette,
                        UpdatedAt = GETDATE(),
                        ProgressPercent = @progress
                    WHERE ProjectId = @pid", conn);

                        cmd.Parameters.AddWithValue("@pixels", pixelsData.ToString());
                        cmd.Parameters.AddWithValue("@targetData", targetData.ToString());
                        cmd.Parameters.AddWithValue("@palette", JsonConvert.SerializeObject(_palette.Select(c => $"#{c.R:X2}{c.G:X2}{c.B:X2}")));
                        cmd.Parameters.AddWithValue("@progress", progressPercent);
                        cmd.Parameters.AddWithValue("@pid", existingId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Прогресс сохранён!\nЗавершено: {progressPercent}%", "Успех");
                    }
                    else
                    {
                        var cmd = new SqlCommand(@"
                    INSERT INTO Projects (UserId, ThemeId, Title, Width, Height, 
                                         CurrentPaletteColors, PixelData, TargetData, FilePath, 
                                         CreatedAt, UpdatedAt, ProgressPercent)
                    VALUES (@uid, @tid, @title, @w, @h, @palette, @pixels, @targetData, @filepath, 
                            GETDATE(), GETDATE(), @progress);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);

                        cmd.Parameters.AddWithValue("@uid", _userId);
                        cmd.Parameters.AddWithValue("@tid", _themeId);
                        cmd.Parameters.AddWithValue("@title", $"{_themeName} - {DateTime.Now:dd.MM.yyyy}");
                        cmd.Parameters.AddWithValue("@w", _gridSize);
                        cmd.Parameters.AddWithValue("@h", _gridSize);
                        cmd.Parameters.AddWithValue("@palette", JsonConvert.SerializeObject(_palette.Select(c => $"#{c.R:X2}{c.G:X2}{c.B:X2}")));
                        cmd.Parameters.AddWithValue("@pixels", pixelsData.ToString());
                        cmd.Parameters.AddWithValue("@targetData", targetData.ToString());
                        cmd.Parameters.AddWithValue("@filepath", "");
                        cmd.Parameters.AddWithValue("@progress", progressPercent);

                        int projectId = (int)cmd.ExecuteScalar();

                        MessageBox.Show($"Проект сохранён!\nID: {projectId}\nЗавершено: {progressPercent}%", "Успех");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        public void LoadProjectData(string pixelDataJson, string targetDataJson, string paletteJson)
        {
            try
            {
                var colors = JsonConvert.DeserializeObject<string[]>(paletteJson);
                _palette = colors.Select(c => ColorTranslator.FromHtml(c)).ToList();

                dynamic targetData = JsonConvert.DeserializeObject(targetDataJson);
                int width = targetData.width;
                int height = targetData.height;

                if (_gridSize != width)
                {
                    _gridSize = width;
                    _cellSize = Math.Max(10, 600 / _gridSize);
                }

                _targetMap = new int[_gridSize, _gridSize];
                _currentMap = new int[_gridSize, _gridSize];

                foreach (var pixel in targetData.pixels)
                {
                    int x = pixel.x;
                    int y = pixel.y;
                    int colorIndex = pixel.colorIndex;

                    if (x >= 0 && x < _gridSize && y >= 0 && y < _gridSize)
                    {
                        _targetMap[x, y] = colorIndex;
                    }
                }

                dynamic currentData = JsonConvert.DeserializeObject(pixelDataJson);
                foreach (var pixel in currentData.pixels)
                {
                    int x = pixel.x;
                    int y = pixel.y;
                    int colorIndex = pixel.colorIndex;

                    if (x >= 0 && x < _gridSize && y >= 0 && y < _gridSize)
                    {
                        _currentMap[x, y] = colorIndex;
                    }
                }

                UpdatePaletteUI();
                RenderCanvas();

                int progress = GetProgressPercent();
                MessageBox.Show($"Проект загружен!\nПрогресс: {progress}%",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }


        public void LoadProjectDataFromConversion(string currentPixelDataJson, string targetPixelDataJson, string paletteJson, int gridSize, int currentProgress)
        {
            try
            {
                _gridSize = gridSize;
                _cellSize = Math.Max(10, 600 / _gridSize);

                _targetMap = new int[_gridSize, _gridSize];
                _currentMap = new int[_gridSize, _gridSize];

                _palette = new List<Color>();

                var paletteArray = JsonConvert.DeserializeObject<List<string>>(paletteJson);

                foreach (var colorStr in paletteArray)
                {
                    string cleanStr = colorStr.Trim().Trim('"');

                    if (cleanStr.StartsWith("#"))
                    {
                        _palette.Add(ColorTranslator.FromHtml(cleanStr));
                    }
                    else if (cleanStr.Contains(","))
                    {
                        var parts = cleanStr.Split(',');
                        if (parts.Length >= 3)
                        {
                            int r = int.Parse(parts[0].Trim());
                            int g = int.Parse(parts[1].Trim());
                            int b = int.Parse(parts[2].Trim());
                            _palette.Add(Color.FromArgb(r, g, b));
                        }
                        else
                        {
                            _palette.Add(Color.Gray);
                        }
                    }
                    else
                    {
                        if (int.TryParse(cleanStr, out int colorIndex))
                        {
                            var basicColors = new[] {
                        Color.Red, Color.Green, Color.Blue, Color.Yellow,
                        Color.Purple, Color.Orange, Color.Cyan, Color.Magenta
                    };
                            if (colorIndex >= 0 && colorIndex < basicColors.Length)
                                _palette.Add(basicColors[colorIndex]);
                            else
                                _palette.Add(Color.Gray);
                        }
                        else
                        {
                            _palette.Add(Color.Gray);
                        }
                    }
                }

                if (_palette.Count == 0)
                {
                    _palette = new List<Color>
            {
                Color.Red, Color.Green, Color.Blue, Color.Yellow,
                Color.Purple, Color.Orange, Color.Cyan, Color.Magenta
            };
                }

                dynamic targetData = JsonConvert.DeserializeObject(targetPixelDataJson);
                foreach (var pixel in targetData.pixels)
                {
                    int x = pixel.x;
                    int y = pixel.y;
                    int colorIndex = pixel.colorIndex;

                    if (x >= 0 && x < _gridSize && y >= 0 && y < _gridSize)
                    {
                        _targetMap[x, y] = colorIndex;
                    }
                }

                dynamic currentData = JsonConvert.DeserializeObject(currentPixelDataJson);
                for (int y = 0; y < _gridSize; y++)
                {
                    for (int x = 0; x < _gridSize; x++)
                    {
                        _currentMap[x, y] = -1;
                    }
                }

                foreach (var pixel in currentData.pixels)
                {
                    int x = pixel.x;
                    int y = pixel.y;
                    int colorIndex = pixel.colorIndex;

                    if (x >= 0 && x < _gridSize && y >= 0 && y < _gridSize && colorIndex != -1)
                    {
                        _currentMap[x, y] = colorIndex;
                    }
                }

                UpdatePaletteUI();
                RenderCanvas();

                int filledCorrectly = 0;
                for (int x = 0; x < _gridSize; x++)
                {
                    for (int y = 0; y < _gridSize; y++)
                    {
                        if (_currentMap[x, y] != -1 && _currentMap[x, y] == _targetMap[x, y])
                        {
                            filledCorrectly++;
                        }
                    }
                }
                int realProgress = (filledCorrectly * 100) / (_gridSize * _gridSize);

                MessageBox.Show($"Проект загружен!\nПрогресс: {realProgress}%\nЦелевые цвета показаны цифрами на клетках.\nНужно раскрасить все клетки в правильные цвета!",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки конвертированных данных: {ex.Message}\n\n{paletteJson}", "Ошибка");
            }
        }

        private void UpdatePaletteUI()
        {
            foreach (Control c in this.Controls)
            {
                if (c is FlowLayoutPanel fp && c.Dock == DockStyle.Bottom)
                {
                    fp.Controls.Clear();
                    for (int i = 0; i < _palette.Count; i++)
                    {
                        int index = i;
                        var btn = new Button
                        {
                            Size = new Size(60, 60),
                            BackColor = _palette[i],
                            FlatStyle = FlatStyle.Flat,
                            Margin = new Padding(5),
                            Font = new Font("Arial", 14, FontStyle.Bold),
                            ForeColor = IsLightColor(_palette[i]) ? Color.Black : Color.White,
                            Text = (i + 1).ToString()
                        };
                        btn.FlatAppearance.BorderSize = (i == _activeColorIndex) ? 4 : 1;
                        btn.FlatAppearance.BorderColor = (i == _activeColorIndex) ? Color.Black : Color.Gray;
                        btn.Click += (s, e) => { _activeColorIndex = index; _isEraser = false; UpdatePaletteUI(); };
                        fp.Controls.Add(btn);
                    }
                    break;
                }
            }
        }
        private void ShowPreview()
        {
            int previewSize = _gridSize * 10;
            var previewBitmap = new Bitmap(previewSize, previewSize);

            using (Graphics g = Graphics.FromImage(previewBitmap))
            {
                g.Clear(Color.White);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

                for (int y = 0; y < _gridSize; y++)
                {
                    for (int x = 0; x < _gridSize; x++)
                    {
                        int currentIdx = _currentMap[x, y];
                        int targetIdx = _targetMap[x, y];

                        int px = x * 10;
                        int py = y * 10;

                        Color fillColor = (currentIdx != -1) ? _palette[currentIdx] : Color.FromArgb(200, _palette[targetIdx]);

                        using (var brush = new SolidBrush(fillColor))
                        {
                            g.FillRectangle(brush, px, py, 10, 10);
                        }
                    }
                }
            }

            var previewForm = new Form
            {
                Text = "🎨 Предпросмотр",
                Size = new Size(previewSize + 40, previewSize + 100),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var pictureBox = new PictureBox
            {
                Image = previewBitmap,
                Size = new Size(previewSize, previewSize),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblInfo = new Label
            {
                Text = $"Завершено: {GetProgressPercent()}%",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = GetProgressPercent() == 100 ? Color.Green : Color.DimGray,
                Location = new Point(10, previewSize + 25),
                AutoSize = true
            };

            var btnClose = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "Закрыть",
                Size = new Size(100, 35),
                Location = new Point(previewSize - 110, previewSize + 20),
                BorderRadius = 10,
                FillColor = Color.Gray
            };
            btnClose.Click += (s, e) => previewForm.Close();

            previewForm.Controls.Add(pictureBox);
            previewForm.Controls.Add(lblInfo);
            previewForm.Controls.Add(btnClose);
            previewForm.ShowDialog();
        }

        private int GetProgressPercent()
        {
            int totalCells = _gridSize * _gridSize;
            int filledCells = 0;

            for (int x = 0; x < _gridSize; x++)
                for (int y = 0; y < _gridSize; y++)
                    if (_currentMap[x, y] != -1 && _currentMap[x, y] == _targetMap[x, y])
                        filledCells++;

            return totalCells > 0 ? (int)((double)filledCells / totalCells * 100) : 0;
        }

        private bool IsLightColor(Color color) => (color.R * 0.299 + color.G * 0.587 + color.B * 0.114) > 186;
    }
}