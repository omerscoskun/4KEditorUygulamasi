using EditorDesk.Application.Dto;
using EditorDesk.Application.Interfaces;
using EditorDesk.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EditorDesk.App.Forms
{
    public partial class ApplicationForm : Form
    {
        private readonly ISubmissionService _service;

        // düzenleme mi yapıyoruz?
        private bool _editMode = false;
        private Guid _currentId = Guid.Empty;
        private DateTime _submittedAt = DateTime.MinValue;
        private Decision _decision = Decision.Bos;
        private DateTime? _decisionAt = null;

        public ApplicationForm(ISubmissionService service)
        {
            InitializeComponent();
            _service = service;
            // Sadece tek bir event bağlanmalı:
            btnBrowseFile.Click += btnBrowseFile_Click_1;
            btnOpenFile.Click += btnOpenFile_Click_1;
            btnSave.Click += btnSave_Click_1;
            btnCancel.Click += btnCancel_Click;
        }

        // >>> HATANIN ÇÖZÜMÜ: Bu metodu ekliyoruz <<<
        public void LoadSubmission(SubmissionDto dto)
        {
            _editMode = true;
            _currentId = dto.Id;
            _submittedAt = dto.SubmittedAt == default ? DateTime.Now : dto.SubmittedAt;
            _decision = dto.Decision;
            _decisionAt = dto.DecisionAt;

            txtAuthorName.Text = dto.AuthorName;
            txtAuthorEmail.Text = dto.AuthorEmail;
            txtPhone.Text = dto.Phone;
            txtTitle.Text = dto.Title;
            txtAuthorNote.Text = dto.AuthorNote ?? string.Empty;
            txtNotes.Text = dto.EditorNotes ?? string.Empty;
            txtFilePath.Text = dto.FilePath ?? string.Empty;

            Text = "Başvuru Düzenle";
            btnSave.Text = "Güncelle";
        }

        private void btnBrowseFile_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Belgeler|*.pdf;*.doc;*.docx;*.epub;*.txt|Tüm Dosyalar|*.*",
                CheckFileExists = true,
                Multiselect = false
            };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                txtFilePath.Text = ofd.FileName; // TextChanged olayı tetiklenir → RefreshOpenFileButton()
            }
        }

        private void btnOpenFile_Click(object? sender, EventArgs e)
        {
            var p = (txtFilePath.Text ?? string.Empty).Trim().Trim('"');
            p = Environment.ExpandEnvironmentVariables(p);

            if (!File.Exists(p))
            {
                MessageBox.Show("Dosya bulunamadı:\n" + p, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshOpenFileButton();
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = p,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshOpenFileButton()
        {
            var p = (txtFilePath.Text ?? string.Empty).Trim().Trim('"');
            // Ortam değişkenlerini genişlet (örn. %USERPROFILE%)
            p = Environment.ExpandEnvironmentVariables(p);

            btnOpenFile.Enabled = !string.IsNullOrWhiteSpace(p) && File.Exists(p);
        }
        private async void btnSave_Click(object? sender, EventArgs e)
        {
            // basit validasyon
            if (string.IsNullOrWhiteSpace(txtAuthorName.Text))
            {
                MessageBox.Show("Yazar adı zorunludur."); return;
            }
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Eser başlığı zorunludur."); return;
            }
            var email = txtAuthorEmail.Text.Trim();
            var phone = txtPhone.Text.Trim();
            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("E-posta veya telefon numarasından en az biri girilmelidir."); return;
            }
            if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
            {
                MessageBox.Show("Geçerli bir e-posta girin."); return;
            }
            if (!string.IsNullOrWhiteSpace(phone) && !IsValidPhone(phone))
            {
                MessageBox.Show("Geçerli bir Türkiye telefon numarası girin."); return;
            }
            try
            {
                var dto = BuildDto();
                if (_editMode)
                {
                    _service.UpdateAsync(dto).GetAwaiter().GetResult();
                }
                else
                {
                    var newId = _service.AddAsync(dto).GetAwaiter().GetResult();
                    _currentId = newId;
                    _editMode = true;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme sırasında hata: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SubmissionDto BuildDto()
        {
            var submitted = _submittedAt == DateTime.MinValue ? DateTime.Now : _submittedAt;
            return new SubmissionDto(
                Id: _editMode ? _currentId : Guid.Empty,
                AuthorName: txtAuthorName.Text.Trim(),
                AuthorEmail: txtAuthorEmail.Text.Trim(),
                Phone: txtPhone.Text.Trim(),
                Title: txtTitle.Text.Trim(),
                SubmittedAt: submitted,
                Decision: _decision,
                DecisionAt: _decisionAt,
                AuthorNote: string.IsNullOrWhiteSpace(txtAuthorNote.Text) ? null : txtAuthorNote.Text.Trim(),
                EditorNotes: string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim(),
                FilePath: string.IsNullOrWhiteSpace(txtFilePath.Text) ? null : txtFilePath.Text.Trim()
            );
        }

        private static bool IsValidEmail(string email)
            => !string.IsNullOrWhiteSpace(email)
               && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static bool IsValidPhone(string phone)
        {
            // Türkiye formatı: 05xxxxxxxxx veya +905xxxxxxxxx
            return System.Text.RegularExpressions.Regex.IsMatch(phone ?? "", @"^(\+90|0)?5\d{9}$");
        }
        private void tlpRoot_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void btnOpenFile_Click_1(object sender, EventArgs e)
        {

        }

        private void btnBrowseFile_Click_1(object sender, EventArgs e)
        {

        }
    }
}
