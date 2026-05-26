namespace PixelNoel.AppForms
{
    partial class MyDrawingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.topPanel = new System.Windows.Forms.Panel();
            this.btnBack = new Guna.UI2.WinForms.Guna2Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gunaTabControl1 = new Guna.UI2.WinForms.Guna2TabControl();
            this.tabMyWorks = new System.Windows.Forms.TabPage();
            this.tabConverter = new System.Windows.Forms.TabPage();
            this.galleryPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblConverterTitle = new System.Windows.Forms.Label();
            this.btnChoosePhoto = new Guna.UI2.WinForms.Guna2Button();
            this.picPreview = new Guna.UI2.WinForms.Guna2PictureBox();
            this.grpSettings = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblSize = new System.Windows.Forms.Label();
            this.cmbSize = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblColors = new System.Windows.Forms.Label();
            this.cmbColors = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnConvert = new Guna.UI2.WinForms.Guna2Button();
            this.guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this.components);
            this.lblFilePath = new System.Windows.Forms.Label();
            this.topPanel.SuspendLayout();
            this.gunaTabControl1.SuspendLayout();
            this.tabMyWorks.SuspendLayout();
            this.tabConverter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.grpSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.White;
            this.topPanel.Controls.Add(this.btnBack);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(1184, 70);
            this.topPanel.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.BorderRadius = 15;
            this.btnBack.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBack.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBack.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBack.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBack.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnBack.Location = new System.Drawing.Point(1020, 15);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 40);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(95, 16);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Мои работы";
            // 
            // gunaTabControl1
            // 
            this.gunaTabControl1.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.gunaTabControl1.Controls.Add(this.tabMyWorks);
            this.gunaTabControl1.Controls.Add(this.tabConverter);
            this.gunaTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gunaTabControl1.ItemSize = new System.Drawing.Size(180, 40);
            this.gunaTabControl1.Location = new System.Drawing.Point(0, 70);
            this.gunaTabControl1.Name = "gunaTabControl1";
            this.gunaTabControl1.SelectedIndex = 0;
            this.gunaTabControl1.Size = new System.Drawing.Size(1184, 691);
            this.gunaTabControl1.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty;
            this.gunaTabControl1.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.gunaTabControl1.TabButtonHoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.gunaTabControl1.TabButtonHoverState.ForeColor = System.Drawing.Color.White;
            this.gunaTabControl1.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.gunaTabControl1.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty;
            this.gunaTabControl1.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.gunaTabControl1.TabButtonIdleState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.gunaTabControl1.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(160)))), ((int)(((byte)(167)))));
            this.gunaTabControl1.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.gunaTabControl1.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty;
            this.gunaTabControl1.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(37)))), ((int)(((byte)(49)))));
            this.gunaTabControl1.TabButtonSelectedState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.gunaTabControl1.TabButtonSelectedState.ForeColor = System.Drawing.Color.White;
            this.gunaTabControl1.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(132)))), ((int)(((byte)(255)))));
            this.gunaTabControl1.TabButtonSize = new System.Drawing.Size(180, 40);
            this.gunaTabControl1.TabIndex = 2;
            this.gunaTabControl1.TabMenuBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            // 
            // tabMyWorks
            // 
            this.tabMyWorks.BackColor = System.Drawing.Color.White;
            this.tabMyWorks.Controls.Add(this.galleryPanel);
            this.tabMyWorks.Location = new System.Drawing.Point(184, 4);
            this.tabMyWorks.Name = "tabMyWorks";
            this.tabMyWorks.Padding = new System.Windows.Forms.Padding(3);
            this.tabMyWorks.Size = new System.Drawing.Size(996, 683);
            this.tabMyWorks.TabIndex = 0;
            this.tabMyWorks.Text = "Мои работы";
            // 
            // tabConverter
            // 
            this.tabConverter.BackColor = System.Drawing.Color.White;
            this.tabConverter.Controls.Add(this.lblFilePath);
            this.tabConverter.Controls.Add(this.btnConvert);
            this.tabConverter.Controls.Add(this.cmbColors);
            this.tabConverter.Controls.Add(this.lblColors);
            this.tabConverter.Controls.Add(this.cmbSize);
            this.tabConverter.Controls.Add(this.grpSettings);
            this.tabConverter.Controls.Add(this.picPreview);
            this.tabConverter.Controls.Add(this.btnChoosePhoto);
            this.tabConverter.Controls.Add(this.lblConverterTitle);
            this.tabConverter.Location = new System.Drawing.Point(184, 4);
            this.tabConverter.Name = "tabConverter";
            this.tabConverter.Padding = new System.Windows.Forms.Padding(3);
            this.tabConverter.Size = new System.Drawing.Size(996, 683);
            this.tabConverter.TabIndex = 1;
            this.tabConverter.Text = "Конвертер фото";
            // 
            // galleryPanel
            // 
            this.galleryPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.galleryPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.galleryPanel.Location = new System.Drawing.Point(3, 3);
            this.galleryPanel.Name = "galleryPanel";
            this.galleryPanel.Padding = new System.Windows.Forms.Padding(20);
            this.galleryPanel.Size = new System.Drawing.Size(990, 677);
            this.galleryPanel.TabIndex = 0;
            // 
            // lblConverterTitle
            // 
            this.lblConverterTitle.AutoSize = true;
            this.lblConverterTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblConverterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblConverterTitle.Location = new System.Drawing.Point(31, 15);
            this.lblConverterTitle.Name = "lblConverterTitle";
            this.lblConverterTitle.Size = new System.Drawing.Size(435, 25);
            this.lblConverterTitle.TabIndex = 0;
            this.lblConverterTitle.Text = "Загрузите своё фото для создания раскраски";
            // 
            // btnChoosePhoto
            // 
            this.btnChoosePhoto.BorderRadius = 15;
            this.btnChoosePhoto.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnChoosePhoto.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnChoosePhoto.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnChoosePhoto.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnChoosePhoto.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnChoosePhoto.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnChoosePhoto.ForeColor = System.Drawing.Color.White;
            this.btnChoosePhoto.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnChoosePhoto.Location = new System.Drawing.Point(30, 85);
            this.btnChoosePhoto.Name = "btnChoosePhoto";
            this.btnChoosePhoto.Size = new System.Drawing.Size(200, 50);
            this.btnChoosePhoto.TabIndex = 1;
            this.btnChoosePhoto.Text = "Выбрать фото";
            this.btnChoosePhoto.Click += new System.EventHandler(this.btnChoosePhoto_Click);
            // 
            // picPreview
            // 
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.ImageRotate = 0F;
            this.picPreview.Location = new System.Drawing.Point(560, 30);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(400, 400);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 2;
            this.picPreview.TabStop = false;
            // 
            // grpSettings
            // 
            this.grpSettings.Controls.Add(this.lblSize);
            this.grpSettings.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.grpSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpSettings.Location = new System.Drawing.Point(30, 150);
            this.grpSettings.Name = "grpSettings";
            this.grpSettings.Size = new System.Drawing.Size(500, 160);
            this.grpSettings.TabIndex = 3;
            this.grpSettings.Text = "Настройки конвертации";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(3, 40);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(96, 17);
            this.lblSize.TabIndex = 4;
            this.lblSize.Text = "Размер сетки:";
            // 
            // cmbSize
            // 
            this.cmbSize.BackColor = System.Drawing.Color.Transparent;
            this.cmbSize.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSize.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSize.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbSize.ItemHeight = 30;
            this.cmbSize.Items.AddRange(new object[] {
            "32x32 (Быстро)",
            "48x48 (Средне)",
            "64x64 (Детально)"});
            this.cmbSize.Location = new System.Drawing.Point(265, 99);
            this.cmbSize.Name = "cmbSize";
            this.cmbSize.Size = new System.Drawing.Size(200, 36);
            this.cmbSize.StartIndex = 1;
            this.cmbSize.TabIndex = 4;
            // 
            // lblColors
            // 
            this.lblColors.AutoSize = true;
            this.lblColors.Location = new System.Drawing.Point(33, 45);
            this.lblColors.Name = "lblColors";
            this.lblColors.Size = new System.Drawing.Size(107, 13);
            this.lblColors.TabIndex = 5;
            this.lblColors.Text = "Количество цветов:";
            // 
            // cmbColors
            // 
            this.cmbColors.BackColor = System.Drawing.Color.Transparent;
            this.cmbColors.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbColors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColors.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbColors.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbColors.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbColors.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbColors.ItemHeight = 30;
            this.cmbColors.Items.AddRange(new object[] {
            "4 цвета",
            "6 цветов",
            "8 цветов",
            "12 цветов"});
            this.cmbColors.Location = new System.Drawing.Point(265, 45);
            this.cmbColors.Name = "cmbColors";
            this.cmbColors.Size = new System.Drawing.Size(200, 36);
            this.cmbColors.StartIndex = 2;
            this.cmbColors.TabIndex = 6;
            // 
            // btnConvert
            // 
            this.btnConvert.BorderRadius = 15;
            this.btnConvert.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnConvert.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnConvert.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnConvert.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnConvert.Enabled = false;
            this.btnConvert.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnConvert.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnConvert.Location = new System.Drawing.Point(30, 330);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(250, 60);
            this.btnConvert.TabIndex = 7;
            this.btnConvert.Text = "Создать раскраску";
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // guna2ShadowForm1
            // 
            this.guna2ShadowForm1.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(176)))), ((int)(((byte)(176)))));
            this.guna2ShadowForm1.TargetForm = this;
            // 
            // lblFilePath
            // 
            this.lblFilePath.AutoSize = true;
            this.lblFilePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblFilePath.Location = new System.Drawing.Point(33, 68);
            this.lblFilePath.Name = "lblFilePath";
            this.lblFilePath.Size = new System.Drawing.Size(92, 13);
            this.lblFilePath.TabIndex = 8;
            this.lblFilePath.Text = "Файл не выбран";
            // 
            // MyDrawingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.gunaTabControl1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.topPanel);
            this.Name = "MyDrawingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Мои рисунки";
            this.topPanel.ResumeLayout(false);
            this.gunaTabControl1.ResumeLayout(false);
            this.tabMyWorks.ResumeLayout(false);
            this.tabConverter.ResumeLayout(false);
            this.tabConverter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.grpSettings.ResumeLayout(false);
            this.grpSettings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel topPanel;
        private Guna.UI2.WinForms.Guna2Button btnBack;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2TabControl gunaTabControl1;
        private System.Windows.Forms.TabPage tabMyWorks;
        private System.Windows.Forms.TabPage tabConverter;
        private System.Windows.Forms.FlowLayoutPanel galleryPanel;
        private Guna.UI2.WinForms.Guna2Button btnChoosePhoto;
        private System.Windows.Forms.Label lblConverterTitle;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSize;
        private Guna.UI2.WinForms.Guna2GroupBox grpSettings;
        private System.Windows.Forms.Label lblSize;
        private Guna.UI2.WinForms.Guna2PictureBox picPreview;
        private Guna.UI2.WinForms.Guna2Button btnConvert;
        private Guna.UI2.WinForms.Guna2ComboBox cmbColors;
        private System.Windows.Forms.Label lblColors;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private System.Windows.Forms.Label lblFilePath;
    }
}