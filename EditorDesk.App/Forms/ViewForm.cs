using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EditorDesk.Application.Dto;

namespace EditorDesk.App.Forms
{
    public partial class ViewForm : Form
    {
        public ViewForm()
        {
            InitializeComponent();
        }

        public void LoadSubmission(SubmissionDto dto)
        {
            lblIdText.Text = dto.Id.ToString();
            lblAuthorNameText.Text = dto.AuthorName;
            lblEmailText.Text = dto.AuthorEmail;
            lblPhoneText.Text = dto.Phone;
            lblTitleText.Text = dto.Title;
            txtAuthorNoteText.Text = NormalizeNewLines(dto.AuthorNote);
            txtEditorNoteText.Text  = NormalizeNewLines(dto.EditorNotes);
            lblSubmittedAtText.Text = dto.SubmittedAt.ToString("g");
            lblDecisionText.Text = dto.Decision.ToString();
            lblEditorText.Text = dto.EditorName ?? string.Empty;
            lblDecisionAtText.Text = dto.DecisionAt?.ToString("g") ?? "-";
            lblFilePathText.Text = dto.FilePath ?? string.Empty;
            btnOpenFile.Enabled = !string.IsNullOrWhiteSpace(dto.FilePath) && File.Exists(dto.FilePath);
        }

        private void btnOpenFile_Click(object? sender, EventArgs e)
        {
            var p = lblFilePathText.Text?.Trim().Trim('"');
            p = Environment.ExpandEnvironmentVariables(p);
            if (!File.Exists(p))
            {
                MessageBox.Show("Dosya bulunamadı:\n" + p, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnOpenFile.Enabled = false;
                return;
            }
            try
            {
                Process.Start(new ProcessStartInfo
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
        private static string NormalizeNewLines(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Tüm varyasyonları tek tipe indir: \n
            var t = input.Replace("\r\n", "\n").Replace("\r", "\n");

            // İstersen gereksiz fazla boş satırları da sadeleştir:
            while (t.Contains("\n\n\n"))
                t = t.Replace("\n\n\n", "\n\n");

            // Son olarak Windows formatına çevir
            return t.Replace("\n", "\r\n");
        }

    }
}
