using MeetingApp.Models;
using MeetingApp.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class AddUserForm : Form
    {
        private TextBox txtFullName, txtUsername, txtEmail, txtTC, txtPassword;
        private Button btnSave, btnCancel;

        public AddUserForm()
        {
            this.Text = "➕ Yeni Kullanıcı Ekle";
            this.Size = new Size(480, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Yeni Kullanıcı Bilgileri",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(420, 30)
            };

            // Ad Soyad
            AddLabel("Ad Soyad:", 70);
            txtFullName = AddTextBox(70);

            // Kullanıcı Adı
            AddLabel("Kullanıcı Adı:", 130);
            txtUsername = AddTextBox(130);

            // E-Posta
            AddLabel("E-Posta:", 190);
            txtEmail = AddTextBox(190);

            // T.C. No
            AddLabel("T.C. Kimlik No:", 250);
            txtTC = AddTextBox(250);

            // Şifre
            AddLabel("Şifre:", 310);
            txtPassword = AddTextBox(310);
            txtPassword.PasswordChar = '●';

            // Kaydet butonu
            btnSave = new Button
            {
                Text = "💾 Kaydet",
                Location = new Point(80, 380),
                Size = new Size(140, 45),
                BackColor = Color.FromArgb(0, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.None
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            // İptal butonu
            btnCancel = new Button
            {
                Text = "❌ İptal",
                Location = new Point(240, 380),
                Size = new Size(140, 45),
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, btnSave, btnCancel
            });
        }

        private void AddLabel(string text, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(20, y + 2),
                Size = new Size(130, 25),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lbl);
        }

        private TextBox AddTextBox(int y)
        {
            var txt = new TextBox
            {
                Location = new Point(160, y),
                Size = new Size(280, 30),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txt);
            return txt;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtTC.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtTC.Text.Length != 11)
            {
                MessageBox.Show("T.C. Kimlik No 11 haneli olmalıdır.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Geçerli bir e-posta adresi girin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Şifre en az 6 karakter olmalıdır.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = new User
            {
                FullName = txtFullName.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                TC = txtTC.Text.Trim()
            };

            bool success = AuthService.CreateUser(user, txtPassword.Text);

            if (!success)
            {
                MessageBox.Show(
                    "Kullanıcı eklenemedi. TC, kullanıcı adı veya e-posta zaten kayıtlı olabilir.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Email bildirimi gönder
            try
            {
                EmailService.SendWelcomeEmail(
                    user.Email,
                    user.FullName,
                    user.Username,
                    txtPassword.Text);
            }
            catch
            {
                // Email gönderilemese bile kullanıcı eklendi
                MessageBox.Show("Kullanıcı eklendi fakat hoş geldin emaili gönderilemedi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
