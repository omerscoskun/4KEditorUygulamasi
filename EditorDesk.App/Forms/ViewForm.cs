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
using EditorDesk.Application.Utils;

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
            txtAuthorNoteText.Text = TextHelper.NormalizeNewLines(dto.AuthorNote);
            txtEditorNoteText.Text  = TextHelper.NormalizeNewLines(dto.EditorNotes);
            lblSubmittedAtText.Text = dto.SubmittedAt.ToString("g");
            lblDecisionText.Text = dto.Decision.ToString();
            lblEditorText.Text = dto.EditorName ?? string.Empty;
            lblDecisionAtText.Text = dto.DecisionAt?.ToString("g") ?? "-";
            lblFilePathText.Text = dto.FilePath ?? string.Empty;
            btnOpenFile.Enabled = !string.IsNullOrWhiteSpace(dto.FilePath) && File.Exists(dto.FilePath);
            lblFileText.Text = dto.Source.ToString() ?? string.Empty;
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
    }
}
