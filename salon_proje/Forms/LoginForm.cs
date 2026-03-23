using MeetingApp.Models;
using MeetingApp.Services;

namespace MeetingApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
         
            this.Text = "Toplantı Yönetim Sistemi - Giriş";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
        }

        private TextBox txtTC, txtEmail, txtPassword;
        private Button btnLogin;
        private Label lblTitle;

        private void BuildUI()
        {
            // Başlık
            lblTitle = new Label
            {
                Text = "🏢 Toplantı Yönetim Sistemi",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(50, 30),
                Size = new Size(400, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // TC
            AddLabel("T.C. Kimlik No:", 100);
            txtTC = AddTextBox(130, false);

            // Email
            AddLabel("E-Posta:", 180);
            txtEmail = AddTextBox(210, false);

            // Şifre
            AddLabel("Şifre:", 260);
            txtPassword = AddTextBox(290, true); // true = şifre gizle

            // Giriş butonu
            btnLogin = new Button
            {
                Text = "Giriş Yap",
                Location = new Point(150, 360),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.Click += BtnLogin_Click;

            this.Controls.AddRange(new Control[] {
                lblTitle, btnLogin
            });
            this.Size = new Size(520, 460);
        }

        private void AddLabel(string text, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(100, y),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lbl);
        }

        private TextBox AddTextBox(int y, bool isPassword)
        {
            var txt = new TextBox
            {
                Location = new Point(100, y),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10)
            };
            if (isPassword) txt.PasswordChar = '●';
            this.Controls.Add(txt);
            return txt;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTC.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = AuthService.Login(
                txtTC.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPassword.Text);

            if (user == null)
            {
                MessageBox.Show(
                    "TC, e-posta veya şifre hatalı ya da hesabınız onaylı değil.",
                    "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.Hide();

            if (user.IsAdmin)
            {
                new AdminDashboardForm(user).Show();
            }
            else
            {
                new UserDashboardForm(user).Show();
            }
        }
    }
}