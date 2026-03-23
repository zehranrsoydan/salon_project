using MeetingApp.Data;
using MeetingApp.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class AddEditSalonForm : Form
    {
        private readonly Salon _salon; // null ise yeni ekleme, dolu ise düzenleme
        private TextBox txtName, txtDescription, txtCapacity;
        private Button btnSave, btnCancel;

        public AddEditSalonForm(Salon salon)
        {
            _salon = salon;
            this.Text = salon == null ? "➕ Yeni Salon Ekle" : "✏️ Salon Düzenle";
            this.Size = new Size(460, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            BuildUI();

            // Düzenleme modunda mevcut verileri doldur
            if (_salon != null)
            {
                txtName.Text = _salon.Name;
                txtDescription.Text = _salon.Description;
                txtCapacity.Text = _salon.Capacity.ToString();
            }
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = _salon == null ? "Yeni Salon Bilgileri" : "Salon Bilgilerini Düzenle",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30)
            };

            AddLabel("Salon Adı:", 80);
            txtName = AddTextBox(80);

            AddLabel("Açıklama:", 140);
            txtDescription = AddTextBox(140);

            AddLabel("Kapasite:", 200);
            txtCapacity = AddTextBox(200);
            txtCapacity.KeyPress += (s, e) =>
            {
                // Sadece sayı girişine izin ver
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
                    e.Handled = true;
            };

            btnSave = new Button
            {
                Text = "💾 Kaydet",
                Location = new Point(60, 295),
                Size = new Size(140, 45),
                BackColor = Color.FromArgb(0, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "❌ İptal",
                Location = new Point(220, 295),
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
                Location = new Point(20, y + 3),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lbl);
        }

        private TextBox AddTextBox(int y)
        {
            var txt = new TextBox
            {
                Location = new Point(150, y),
                Size = new Size(270, 30),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txt);
            return txt;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Salon adı boş olamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCapacity.Text) ||
                !int.TryParse(txtCapacity.Text, out int kapasite) || kapasite <= 0)
            {
                MessageBox.Show("Geçerli bir kapasite giriniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_salon == null)
            {
                // Yeni salon ekle
                var yeniSalon = new Salon
                {
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    Capacity = kapasite,
                    IsActive = true
                };
                DatabaseHelper.AddSalon(yeniSalon);
            }
            else
            {
                // Mevcut salonu güncelle
                _salon.Name = txtName.Text.Trim();
                _salon.Description = txtDescription.Text.Trim();
                _salon.Capacity = kapasite;
                DatabaseHelper.UpdateSalon(_salon);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
