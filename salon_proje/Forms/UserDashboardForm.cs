using MeetingApp.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class UserDashboardForm : Form
    {
        private readonly User _user;

        public UserDashboardForm(User user)
        {
            _user = user;
            this.Text = "Kullanıcı Paneli";
            this.Size = new Size(650, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += (s, e) => Application.Exit();
            BuildUI();
        }

        private void BuildUI()
        {
            // Üst başlık paneli
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(0, 120, 215)
            };

            var lblWelcome = new Label
            {
                Text = $"👋 Hoş geldiniz, {_user.FullName}",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                Size = new Size(500, 35)
            };

            var lblEmail = new Label
            {
                Text = $"📧 {_user.Email}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LightCyan,
                Location = new Point(22, 50),
                Size = new Size(400, 20)
            };

            pnlHeader.Controls.AddRange(new Control[] { lblWelcome, lblEmail });

            // Uyarı — erken çıkış cezası varsa göster
            if (_user.IsEarlyLeaver)
            {
                var pnlWarning = new Panel
                {
                    Location = new Point(15, 100),
                    Size = new Size(605, 50),
                    BackColor = Color.FromArgb(255, 230, 230),
                    BorderStyle = BorderStyle.FixedSingle
                };
                var lblWarning = new Label
                {
                    Text = "⚠️ Önceki bir toplantıdan erken ayrıldığınız için " +
                           "yeni toplantılara başvuru YAPAMAZSINIZı",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.DarkRed,
                    Location = new Point(10, 5),
                    Size = new Size(580, 38),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                pnlWarning.Controls.Add(lblWarning);
                this.Controls.Add(pnlWarning);
            }

            // Menü kartları
            int startY = _user.IsEarlyLeaver ? 165 : 110;

            CreateMenuCard(
                "📅 Toplantılara Başvur",
                "Mevcut toplantıları görüntüle ve başvur",
                15, startY,
                Color.FromArgb(0, 150, 80),
                () =>
                {
                    if (_user.IsEarlyLeaver)
                    {
                        MessageBox.Show(
                            "Erken çıkış cezanız nedeniyle başvuru yapamazsınız.",
                            "Erişim Engellendi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                    new MeetingListForm(_user).ShowDialog();
                });

            CreateMenuCard(
                "📋 Başvurularım",
                "Yaptığım başvuruları ve durumlarını görüntüle",
                15, startY + 120,
                Color.FromArgb(0, 100, 180),
                () => new MyApplicationsForm(_user).ShowDialog());

            CreateMenuCard(
                "👤 Profilim",
                "Kişisel bilgilerimi görüntüle",
                15, startY + 240,
                Color.FromArgb(120, 80, 160),
                () => new ProfileForm(_user).ShowDialog());

            // Çıkış butonu
            var btnLogout = new Button
            {
                Text = "🚪 Çıkış Yap",
                Location = new Point(490, startY + 240),
                Size = new Size(140, 55),
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                this.Hide();
                new LoginForm().Show();
            };

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, btnLogout
            });
        }

        private void CreateMenuCard(string title, string subtitle,
            int x, int y, Color color, Action onClick)
        {
            var pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(460, 100),
                BackColor = color,
                Cursor = Cursors.Hand
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 15),
                Size = new Size(430, 30)
            };

            var lblSub = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(220, 255, 220),
                Location = new Point(17, 48),
                Size = new Size(430, 22)
            };

            var lblArrow = new Label
            {
                Text = "›",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(420, 25),
                Size = new Size(30, 50)
            };

            pnl.Controls.AddRange(new Control[] { lblTitle, lblSub, lblArrow });
            pnl.Click += (s, e) => onClick();
            lblTitle.Click += (s, e) => onClick();
            lblSub.Click += (s, e) => onClick();
            lblArrow.Click += (s, e) => onClick();

            this.Controls.Add(pnl);
        }
    }
}