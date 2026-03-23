using MeetingApp.Models;

namespace MeetingApp.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private readonly User _admin;

        public AdminDashboardForm(User admin)
        {
            _admin = admin;

            this.Text = "Admin Paneli";
            this.Size = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += (s, e) => Application.Exit();
            BuildUI();
        }

        private void BuildUI()
        {
            var lblWelcome = new Label
            {
                Text = $"Hoş geldiniz, {_admin.FullName}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(30, 20),
                Size = new Size(400, 35)
            };

            // Menü butonları
            string[] buttonLabels = {
                "👤 Kullanıcı Yönetimi",
                "🏠 Salon Yönetimi",
                "📅 Toplantı Yönetimi",
                "✅ Başvuru Onay/Red",
                "📱 QR Kod Tara"
            };

            for (int i = 0; i < buttonLabels.Length; i++)
            {
                int index = i; // closure için
                var btn = new Button
                {
                    Text = buttonLabels[i],
                    Location = new Point(200, 90 + i * 70),
                    Size = new Size(280, 55),
                    Font = new Font("Segoe UI", 11),
                    BackColor = Color.FromArgb(0, 120, 215),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btn.Click += (s, e) => OpenMenu(index);
                this.Controls.Add(btn);
            }

            this.Controls.Add(lblWelcome);
        }

        private void InitializeComponent()
        {

        }

        private void OpenMenu(int index)
        {
            Form form = index switch
            {
                0 => new AdminUsersForm(),
                1 => new AdminSalonsForm(),
                2 => new AdminMeetingsForm(),
                3 => new AdminApplicationsForm(),
                4 => new QrScanForm(),
                _ => null
            };
            form?.ShowDialog();
        }
    }
}