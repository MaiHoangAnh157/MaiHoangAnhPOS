namespace MaiHoangAnhPOS
{
    public partial class Form1 : Form
    {
        private string _RoleID;
        private string _username;
        public Form1(string roleID, string username)
        {
            InitializeComponent();
            this._RoleID = roleID;
            this._username = username;
            ApplyRolePermissions();
        }
        private void ApplyRolePermissions()
        {
            btThucDon.Visible = false;
            btDoanhThu.Visible = false;
            btHoaDon.Visible = false;
            btChonBan.Visible = false;
            btTaoOrder.Visible = false;
            if (_RoleID == "1")     // Admin
            {
                btThucDon.Visible = true;
                btDoanhThu.Visible = true;
                btHoaDon.Visible = true;
                btChonBan.Visible = true;
                btTaoOrder.Visible = true;
                adminToolStripMenuItem.Visible = true;
                managerToolStripMenuItem.Visible = true;
                staffToolStripMenuItem.Visible = true;
            }
            else if (_RoleID == "2")  // Qu?n lý
            {
                btThucDon.Visible = true;
                btDoanhThu.Visible = true;

                btHoaDon.Visible = false;
                btChonBan.Visible = false;
                btTaoOrder.Visible = false;
                adminToolStripMenuItem.Visible = false;
                managerToolStripMenuItem.DropDownItems.Add(changePasswordToolStripMenuItem);
                managerToolStripMenuItem.DropDownItems.Add(LogoutToolStripMenuItem);

            }
            else if (_RoleID == "3") // Nhân viên
            {
                btThucDon.Visible = true;
                btHoaDon.Visible = true;
                btChonBan.Visible = true;
                btTaoOrder.Visible = true;
                btDoanhThu.Visible = false;
                staffToolStripMenuItem.DropDownItems.Add(changePasswordToolStripMenuItem);
                staffToolStripMenuItem.DropDownItems.Add(LogoutToolStripMenuItem);
                this.adminToolStripMenuItem.Visible = false;
                this.managerToolStripMenuItem.Visible = false;

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btThucDon_Click(object sender, EventArgs e)
        {

        }

        private void staffToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
