using System;
using System.Drawing;
using System.Windows.Forms;
using FleetMS.Database;

namespace FleetMS.Forms
{
    public partial class DashboardForm : Form
    {
        private string _userName;
        private string _userRole;

        public DashboardForm(string userName, string userRole)
        {
            InitializeComponent();
            _userName = userName;
            _userRole = userRole;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Fleet Management System - Dashboard";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Top Panel
            Panel topPanel = new Panel();
            topPanel.Size = new Size(1100, 60);
            topPanel.Location = new Point(0, 0);
            topPanel.BackColor = Color.FromArgb(30, 30, 60);
            this.Controls.Add(topPanel);

            Label lblTitle = new Label();
            lblTitle.Text = "FLEET MANAGEMENT SYSTEM";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;
            topPanel.Controls.Add(lblTitle);

            Label lblUser = new Label();
            lblUser.Text = $"Welcome: {_userName} | Role: {_userRole}";
            lblUser.ForeColor = Color.LightGray;
            lblUser.Font = new Font("Arial", 9);
            lblUser.Location = new Point(750, 22);
            lblUser.AutoSize = true;
            topPanel.Controls.Add(lblUser);

            // Left Menu Panel
            Panel menuPanel = new Panel();
            menuPanel.Size = new Size(200, 590);
            menuPanel.Location = new Point(0, 60);
            menuPanel.BackColor = Color.FromArgb(44, 44, 84);
            this.Controls.Add(menuPanel);

            // Menu Buttons
            string[] menus = {
                "Dashboard", "Vehicles", "Drivers",
                "Trips", "Fuel Logs", "Maintenance",
                "Reports", "Logout"
            };

            for (int i = 0; i < menus.Length; i++)
            {
                Button btn = new Button();
                btn.Text = menus[i];
                btn.Size = new Size(200, 50);
                btn.Location = new Point(0, i * 55 + 10);
                btn.BackColor = Color.FromArgb(44, 44, 84);
                btn.ForeColor = Color.White;
                btn.Font = new Font("Arial", 10);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(15, 0, 0, 0);
                btn.Cursor = Cursors.Hand;
                btn.Tag = menus[i];
                btn.Click += MenuButton_Click;
                menuPanel.Controls.Add(btn);
            }

            // Main Content Panel
            Panel contentPanel = new Panel();
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(880, 590);
            contentPanel.Location = new Point(205, 60);
            contentPanel.BackColor = Color.FromArgb(240, 242, 245);
            this.Controls.Add(contentPanel);

            // Stat Cards
            LoadStatCards(contentPanel);
        }

        private void LoadStatCards(Panel parent)
        {
            // Total Vehicles
            var dt1 = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(*) as cnt FROM Vehicles");
            string totalVehicles = dt1.Rows.Count > 0 ?
                dt1.Rows[0]["cnt"].ToString() : "0";

            // Active Trips
            var dt2 = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(*) as cnt FROM Trips " +
                "WHERE Status='InProgress'");
            string activeTrips = dt2.Rows.Count > 0 ?
                dt2.Rows[0]["cnt"].ToString() : "0";

            // Total Drivers
            var dt3 = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(*) as cnt FROM Users " +
                "WHERE Role='Driver'");
            string totalDrivers = dt3.Rows.Count > 0 ?
                dt3.Rows[0]["cnt"].ToString() : "0";

            // Maintenance Due
            var dt4 = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(*) as cnt FROM MaintenanceLogs");
            string maintenance = dt4.Rows.Count > 0 ?
                dt4.Rows[0]["cnt"].ToString() : "0";

            // Create Cards
            CreateStatCard(parent, "Total Vehicles",
                totalVehicles, Color.FromArgb(0, 122, 204), 20, 20);
            CreateStatCard(parent, "Active Trips",
                activeTrips, Color.FromArgb(0, 180, 100), 230, 20);
            CreateStatCard(parent, "Total Drivers",
                totalDrivers, Color.FromArgb(255, 140, 0), 440, 20);
            CreateStatCard(parent, "Maintenance",
                maintenance, Color.FromArgb(200, 50, 50), 650, 20);

            // Welcome message
            Label lblWelcome = new Label();
            lblWelcome.Text = $"Welcome back, {_userName}!\n\n" +
                "Use the left menu to navigate.";
            lblWelcome.Font = new Font("Arial", 12);
            lblWelcome.ForeColor = Color.FromArgb(80, 80, 80);
            lblWelcome.Location = new Point(20, 180);
            lblWelcome.AutoSize = true;
            parent.Controls.Add(lblWelcome);
        }

        private void CreateStatCard(Panel parent, string title,
            string value, Color color, int x, int y)
        {
            Panel card = new Panel();
            card.Size = new Size(190, 120);
            card.Location = new Point(x, y);
            card.BackColor = Color.White;
            parent.Controls.Add(card);

            Panel colorBar = new Panel();
            colorBar.Size = new Size(190, 8);
            colorBar.Location = new Point(0, 0);
            colorBar.BackColor = color;
            card.Controls.Add(colorBar);

            Label lblVal = new Label();
            lblVal.Text = value;
            lblVal.Font = new Font("Arial", 28, FontStyle.Bold);
            lblVal.ForeColor = color;
            lblVal.Location = new Point(15, 20);
            lblVal.AutoSize = true;
            card.Controls.Add(lblVal);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Arial", 10);
            lblTitle.ForeColor = Color.Gray;
            lblTitle.Location = new Point(15, 75);
            lblTitle.AutoSize = true;
            card.Controls.Add(lblTitle);
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string menu = btn.Tag.ToString();

            if (menu == "Logout")
            {
                var result = MessageBox.Show(
                    "Logout karna chahte hain?", "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
                return;
            }

            MessageBox.Show($"{menu} module coming soon!",
                "Info", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
