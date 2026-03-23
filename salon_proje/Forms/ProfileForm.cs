using MeetingApp.Forms;
using MeetingApp.Models;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class ProfileForm : Form
    {
        public ProfileForm(User user)
        {
            this.Text = "👤 Profilim";
            this.Size = new Size(420, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(0, 120, 215)
            };

            var lblName = new Label
            {
                Text = $"👤 {user.FullName}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlTop.Controls.Add(lblName);

            int y = 90;
            AddInfoRow("Ad Soyad:", user.FullName, y); y += 50;
            AddInfoRow("Kullanıcı Adı:", user.Username, y); y += 50;
            AddInfoRow("E-Posta:", user.Email, y); y += 50;
            AddInfoRow("T.C. No:", user.TC[..3] + "****" + user.TC[^2..], y); y += 50;
            AddInfoRow("Durum:", user.IsEarlyLeaver ?
                "⚠️ Erken Çıkış Cezalı" : "✔️ Normal", y);

            this.Controls.Add(pnlTop);
        }

        private void AddInfoRow(string label, string value, int y)
        {
            var lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, y),
                Size = new Size(130, 28),
                ForeColor = Color.Gray
            };
            var val = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 10),
                Location = new Point(160, y),
                Size = new Size(220, 28)
            };
            this.Controls.AddRange(new Control[] { lbl, val });
        }
    }
}
