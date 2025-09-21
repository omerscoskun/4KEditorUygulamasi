using EditorDesk.Application.Dto;   // sende Dto olarak görünüyor
using EditorDesk.Domain.Enum;
using System;
using System.Windows.Forms;

namespace EditorDesk.App.Forms
{
    public partial class DecisionDialog : Form
    {
        public Decision SelectedDecision { get; private set; } = Decision.Bos;
        public string? DecisionNote => txtDecisionNote.Text;
        public string? EditorName => cmbEditor.SelectedItem?.ToString();

        public DecisionDialog()
        {
            InitializeComponent();
            LoadEditors();
            // Karar seçeneklerini güncelle
            rbNone.Text = "Boş";
            rbAccepted.Text = "Kabul";
            rbReviseKabul.Text = "Revize-Kabul";
            rbRevizeRed.Text = "Revize-Red";
            rbRejected.Text = "Red";
        }

        private void LoadEditors()
        {
            var editors = SettingsForm.GetEditors();
            cmbEditor.Items.Clear();
            cmbEditor.Items.AddRange(editors.ToArray());
            if (editors.Count > 0)
                cmbEditor.SelectedIndex = 0;
        }

        public void Bind(SubmissionDto dto)
        {
            lblSummary.Text = $"{dto.AuthorName} — {dto.Title}";
            rbNone.Checked = dto.Decision == Decision.Bos;
            rbAccepted.Checked = dto.Decision == Decision.Kabul;
            rbReviseKabul.Checked = dto.Decision == Decision.RevizeKabul;
            rbRevizeRed.Checked = dto.Decision == Decision.RevizeRed;
            rbRejected.Checked = dto.Decision == Decision.Red;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (rbAccepted.Checked) SelectedDecision = Decision.Kabul;
            else if (rbReviseKabul.Checked) SelectedDecision = Decision.RevizeKabul;
            else if (rbRevizeRed.Checked) SelectedDecision = Decision.RevizeRed;
            else if (rbRejected.Checked) SelectedDecision = Decision.Red;
            else SelectedDecision = Decision.Bos;

            if (string.IsNullOrWhiteSpace(EditorName))
            {
                MessageBox.Show("Lütfen bir editör seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
