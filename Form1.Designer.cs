namespace MaiHoangAnhPOS
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            panel1 = new Panel();
            btDoanhThu = new Button();
            btTaoOrder = new Button();
            btChonBan = new Button();
            btHoaDon = new Button();
            btThucDon = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            menuStrip3 = new MenuStrip();
            adminToolStripMenuItem = new ToolStripMenuItem();
            InforAdminToolStripMenuItem = new ToolStripMenuItem();
            changePasswordToolStripMenuItem = new ToolStripMenuItem();
            LogoutToolStripMenuItem = new ToolStripMenuItem();
            managerToolStripMenuItem = new ToolStripMenuItem();
            staffToolStripMenuItem = new ToolStripMenuItem();
            InforStaffToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip3.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 224, 192);
            panel1.Controls.Add(btDoanhThu);
            panel1.Controls.Add(btTaoOrder);
            panel1.Controls.Add(btChonBan);
            panel1.Controls.Add(btHoaDon);
            panel1.Controls.Add(btThucDon);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 54);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 884);
            panel1.TabIndex = 5;
            // 
            // btDoanhThu
            // 
            btDoanhThu.BackColor = Color.FromArgb(78, 52, 46);
            btDoanhThu.FlatStyle = FlatStyle.Popup;
            btDoanhThu.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btDoanhThu.ForeColor = SystemColors.ControlLightLight;
            btDoanhThu.Location = new Point(13, 358);
            btDoanhThu.Margin = new Padding(4);
            btDoanhThu.Name = "btDoanhThu";
            btDoanhThu.Size = new Size(282, 48);
            btDoanhThu.TabIndex = 3;
            btDoanhThu.Text = "Doanh thu";
            btDoanhThu.UseVisualStyleBackColor = false;
            btDoanhThu.Visible = false;
            // 
            // btTaoOrder
            // 
            btTaoOrder.BackColor = Color.FromArgb(78, 52, 46);
            btTaoOrder.FlatStyle = FlatStyle.Popup;
            btTaoOrder.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btTaoOrder.ForeColor = SystemColors.ControlLightLight;
            btTaoOrder.Location = new Point(13, 501);
            btTaoOrder.Margin = new Padding(4);
            btTaoOrder.Name = "btTaoOrder";
            btTaoOrder.Size = new Size(282, 48);
            btTaoOrder.TabIndex = 6;
            btTaoOrder.Text = "Tạo Order";
            btTaoOrder.UseVisualStyleBackColor = false;
            btTaoOrder.Visible = false;
            // 
            // btChonBan
            // 
            btChonBan.BackColor = Color.FromArgb(78, 52, 46);
            btChonBan.FlatStyle = FlatStyle.Popup;
            btChonBan.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btChonBan.ForeColor = SystemColors.ControlLightLight;
            btChonBan.Location = new Point(13, 427);
            btChonBan.Margin = new Padding(4);
            btChonBan.Name = "btChonBan";
            btChonBan.Size = new Size(282, 48);
            btChonBan.TabIndex = 5;
            btChonBan.Text = "Chọn bàn";
            btChonBan.UseVisualStyleBackColor = false;
            btChonBan.Visible = false;
            // 
            // btHoaDon
            // 
            btHoaDon.BackColor = Color.FromArgb(78, 52, 46);
            btHoaDon.FlatStyle = FlatStyle.Popup;
            btHoaDon.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btHoaDon.ForeColor = SystemColors.ControlLightLight;
            btHoaDon.Location = new Point(15, 568);
            btHoaDon.Margin = new Padding(4);
            btHoaDon.Name = "btHoaDon";
            btHoaDon.Size = new Size(282, 48);
            btHoaDon.TabIndex = 4;
            btHoaDon.Text = "Hóa đơn";
            btHoaDon.UseVisualStyleBackColor = false;
            btHoaDon.Visible = false;
            // 
            // btThucDon
            // 
            btThucDon.BackColor = Color.FromArgb(78, 52, 46);
            btThucDon.FlatStyle = FlatStyle.Popup;
            btThucDon.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btThucDon.ForeColor = SystemColors.ControlLightLight;
            btThucDon.Location = new Point(15, 291);
            btThucDon.Margin = new Padding(4);
            btThucDon.Name = "btThucDon";
            btThucDon.Size = new Size(282, 48);
            btThucDon.TabIndex = 2;
            btThucDon.Text = "Thực đơn";
            btThucDon.UseVisualStyleBackColor = false;
            btThucDon.Visible = false;
            btThucDon.Click += btThucDon_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(54, 192);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(211, 32);
            label1.TabIndex = 1;
            label1.Text = "Chào mừng bạn !";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(15, 16);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(282, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // menuStrip3
            // 
            menuStrip3.ImageScalingSize = new Size(20, 20);
            menuStrip3.Items.AddRange(new ToolStripItem[] { adminToolStripMenuItem, managerToolStripMenuItem, staffToolStripMenuItem });
            menuStrip3.Location = new Point(0, 24);
            menuStrip3.Name = "menuStrip3";
            menuStrip3.Padding = new Padding(8, 2, 0, 2);
            menuStrip3.Size = new Size(800, 33);
            menuStrip3.TabIndex = 6;
            menuStrip3.Text = "menuStrip3";
            // 
            // adminToolStripMenuItem
            // 
            adminToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { InforAdminToolStripMenuItem, changePasswordToolStripMenuItem, LogoutToolStripMenuItem });
            adminToolStripMenuItem.Name = "adminToolStripMenuItem";
            adminToolStripMenuItem.Size = new Size(81, 29);
            adminToolStripMenuItem.Text = "Admin";
            // 
            // InforAdminToolStripMenuItem
            // 
            InforAdminToolStripMenuItem.Name = "InforAdminToolStripMenuItem";
            InforAdminToolStripMenuItem.Size = new Size(270, 34);
            InforAdminToolStripMenuItem.Text = "Thông tin";
            // 
            // changePasswordToolStripMenuItem
            // 
            changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            changePasswordToolStripMenuItem.Size = new Size(270, 34);
            changePasswordToolStripMenuItem.Text = "Đổi mật khẩu";
            // 
            // LogoutToolStripMenuItem
            // 
            LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem";
            LogoutToolStripMenuItem.Size = new Size(270, 34);
            LogoutToolStripMenuItem.Text = "Đăng xuất";
            // 
            // managerToolStripMenuItem
            // 
            managerToolStripMenuItem.Name = "managerToolStripMenuItem";
            managerToolStripMenuItem.Size = new Size(89, 29);
            managerToolStripMenuItem.Text = "Quản lý";
            // 
            // staffToolStripMenuItem
            // 
            staffToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { InforStaffToolStripMenuItem });
            staffToolStripMenuItem.Name = "staffToolStripMenuItem";
            staffToolStripMenuItem.Size = new Size(107, 29);
            staffToolStripMenuItem.Text = "Nhân viên";
            // 
            // InforStaffToolStripMenuItem
            // 
            InforStaffToolStripMenuItem.Name = "InforStaffToolStripMenuItem";
            InforStaffToolStripMenuItem.Size = new Size(270, 34);
            InforStaffToolStripMenuItem.Text = "Thông tin";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 932);
            Controls.Add(menuStrip3);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            menuStrip3.ResumeLayout(false);
            menuStrip3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private Panel panel1;
        private Button btDoanhThu;
        private Button btTaoOrder;
        private Button btChonBan;
        private Button btHoaDon;
        private Button btThucDon;
        private Label label1;
        private PictureBox pictureBox1;
        private MenuStrip menuStrip3;
        private ToolStripMenuItem adminToolStripMenuItem;
        private ToolStripMenuItem InforAdminToolStripMenuItem;
        private ToolStripMenuItem changePasswordToolStripMenuItem;
        private ToolStripMenuItem LogoutToolStripMenuItem;
        private ToolStripMenuItem managerToolStripMenuItem;
        private ToolStripMenuItem staffToolStripMenuItem;
        private ToolStripMenuItem InforStaffToolStripMenuItem;
    }
}
