using System;
using Microsoft.Data.Sqlite;
using System.Drawing;
using System.Windows.Forms;
using FleetMS.Database;

namespace FleetMS.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnCancel;

        public LoginForm()
        {
            SetupForm();
            DatabaseHelper.InitializeDatabase();
        }

        private void SetupForm()
        {
            this.Text = "Fleet Management System - Login";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 60);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "FLEET MANAGEMENT";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitle.AutoSize = false;
            lblTitle.Width = 400;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(20, 30);
            this.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Please login to continue";
            lblSub.ForeColor = Color.LightGray;
            lblSub.Font = new Font("Arial", 9);
            lblSub.AutoSize = false;
            lblSub.Width = 400;
            lblSub.TextAlign = ContentAlignment.MiddleCenter;
            lblSub.Location = new Point(20, 65);
            this.Controls.Add(lblSub);

            Label lblUser = new Label();
            lblUser.Text = "Username:";
            lblUser.ForeColor = Color.White;
            lblUser.Font = new Font("Arial", 10);
            lblUser.Location = new Point(60, 120);
            lblUser.AutoSize = true;
            this.Controls.Add(lblUser);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(60, 145);
            txtUsername.Size = new Size(310, 30);
            txtUsername.Font = new Font("Arial", 11);
            txtUsername.BackColor = Color.FromArgb(50, 50, 80);
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtUsername);

            Label lblPass = new Label();
            lblPass.Text = "Password:";
            lblPass.ForeColor = Color.White;
            lblPass.Font = new Font("Arial", 10);
            lblPass.Location = new Point(60, 185);
            lblPass.AutoSize = true;
            this.Controls.Add(lblPass);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(60, 210);
            txtPassword.Size = new Size(310, 30);
            txtPassword.Font = new Font("Arial", 11);
            txtPassword.PasswordChar = '*';
            txtPassword.BackColor = Color.FromArgb(50, 50, 80);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtPassword);

            btnLogin = new Button();
            btnLogin.Text = "LOGIN";
            btnLogin.Location = new Point(60, 265);
            btnLogin.Size = new Size(140, 40);
            btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Arial", 11, FontStyle.Bold);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += btnLogin_Click;
            this.Controls.Add(btnLogin);

            btnCancel = new Button();
            btnCancel.Text = "CANCEL";
            btnCancel.Location = new Point(230, 265);
            btnCancel.Size = new Size(140, 40);
            btnCancel.BackColor = Color.FromArgb(200, 50, 50);
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = new Font("Arial", 11, FontStyle.Bold);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += btnCancel_Click;
            this.Controls.Add(btnCancel);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username aur Password darain!",
                    "Warning", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string sql = "SELECT * FROM Users WHERE " +
                         "Username=@u AND IsActive=1";

            var dt = DatabaseHelper.ExecuteQuery(sql,
                new SqliteParameter[] {
                    new SqliteParameter("@u", username)
                });

            if (dt.Rows.Count > 0)
            {
                string dbPass = dt.Rows[0]["Password"].ToString();
                bool valid = BCrypt.Net.BCrypt.Verify(password, dbPass);

                if (valid)
                {
                    string role = dt.Rows[0]["Role"].ToString();
                    string name = dt.Rows[0]["FullName"].ToString();
                    this.Hide();
                    var dashboard = new DashboardForm(name, role);
                    dashboard.FormClosed += (s, args) => this.Close();
                    dashboard.Show();
                }
                else
                {
                    MessageBox.Show("Password galat hai!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            else
            {
                MessageBox.Show("Username nahi mila!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}