using MeetingApp.Models;
using MeetingApp.Services;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class QrDisplayForm : Form
    {
        private readonly Meeting _meeting;
        private PictureBox pictureBox;
        private Button btnSave, btnPrint, btnClose;

        public QrDisplayForm(Meeting meeting)
        {
            _meeting = meeting;
            this.Text = $"📱 QR Kod — {meeting.Title}";
            this.Size = new Size(450, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = _meeting.Title,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(20, 15),
                Size = new Size(400, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblInfo = new Label
            {
                Text = $"📅 {_meeting.MeetingDate:dd.MM.yyyy HH:mm}  —  " +
                       $"🏠 {_meeting.SalonName}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, 48),
                Size = new Size(400, 22),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray
            };

            // QR kod görseli
            pictureBox = new PictureBox
            {
                Location = new Point(75, 80),
                Size = new Size(280, 280),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BorderStyle = BorderStyle.FixedSingle,
                Image = QrService.GenerateQrBitmap(_meeting.QrToken)
            };

            var lblToken = new Label
            {
                Text = $"Token: {_meeting.QrToken[..8]}...",
                Font = new Font("Segoe UI", 8),
                Location = new Point(20, 370),
                Size = new Size(400, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray
            };

            btnSave = new Button
            {
                Text = "💾 PNG Kaydet",
                Location = new Point(20, 405),
                Size = new Size(120, 42),
                BackColor = Color.FromArgb(0, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnPrint = new Button
            {
                Text = "🖨️ Yazdır",
                Location = new Point(155, 405),
                Size = new Size(120, 42),
                BackColor = Color.FromArgb(0, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;

            btnClose = new Button
            {
                Text = "✖ Kapat",
                Location = new Point(290, 405),
                Size = new Size(120, 42),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnClose.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblInfo, pictureBox, lblToken,
                btnSave, btnPrint, btnClose
            });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "PNG Dosyası|*.png",
                FileName = $"QR_{_meeting.Title}_{_meeting.MeetingDate:yyyyMMdd}"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                QrService.SaveQrToFile(_meeting.QrToken, dialog.FileName);
                MessageBox.Show("QR kod kaydedildi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            var pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                var img = QrService.GenerateQrBitmap(_meeting.QrToken);
                ev.Graphics.DrawString(
                    _meeting.Title,
                    new Font("Segoe UI", 16, FontStyle.Bold),
                    Brushes.Black,
                    new PointF(100, 50));

                ev.Graphics.DrawString(
                    $"{_meeting.MeetingDate:dd.MM.yyyy HH:mm} — {_meeting.SalonName}",
                    new Font("Segoe UI", 10),
                    Brushes.Gray,
                    new PointF(100, 90));

                ev.Graphics.DrawImage(img, new Rectangle(100, 120, 300, 300));
            };

            var preview = new PrintPreviewDialog { Document = pd };
            preview.ShowDialog();
        }
    }
}
