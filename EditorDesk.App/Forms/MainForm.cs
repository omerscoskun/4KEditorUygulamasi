using EditorDesk.App.Forms;
using EditorDesk.Application.Dto;
using EditorDesk.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace EditorDesk.App
{
    public partial class MainForm : Form
    {
        private readonly ISubmissionService _service;
        private readonly IServiceProvider _sp;
        private List<SubmissionDto> _all = new();
        private List<SubmissionDto> _filtered = new();
        public MainForm(ISubmissionService service, IServiceProvider sp)
        {
            InitializeComponent();
            _service = service;
            _sp = sp;
            cmbDecisionFilter.Items.AddRange(new object[] { "Hepsi", "Kabul", "Revize", "Red", "Boþ" });
            cmbDecisionFilter.SelectedIndex = 0;
            dgvSubmissions.AutoGenerateColumns = false; // designer’da kolonlarý ekle/gizle
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await RefreshGrid();
        }

        private async Task RefreshGrid()
        {
            _all = (await _service.GetAllAsync()).ToList();
            ApplyFilter();
        }

        private class SubmissionGridModel
        {
            public Guid Id { get; set; }
            public string AuthorName { get; set; } = string.Empty;
            public string AuthorEmail { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Source { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public DateTime SubmittedAt { get; set; }
            public string Decision { get; set; } = string.Empty;
            public string EditorName { get; set; } = string.Empty;
            public DateTime? DecisionAt { get; set; }
            public string? AuthorNote { get; set; }
            public string? EditorNotes { get; set; }
            public string? FilePath { get; set; }
        }

        private void ApplyFilter()
        {
            IEnumerable<SubmissionDto> q = _all;

            // Decision filtresi
            var sel = cmbDecisionFilter.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(sel) && sel != "Hepsi")
                q = q.Where(x => x.Decision.ToString() == sel);

            // Arama
            var s = txtSearch.Text?.Trim().ToLowerInvariant();
            if (!string.IsNullOrEmpty(s))
                q = q.Where(x =>
                    x.AuthorName.ToLower().Contains(s) ||
                    x.AuthorEmail.ToLower().Contains(s) ||
                    x.Phone.ToLower().Contains(s) ||
                    x.Title.ToLower().Contains(s));

            _filtered = q.OrderByDescending(x => x.SubmittedAt).ToList();

            // Yeni grid modeli ile doldur
            var gridList = _filtered.Select(x => new SubmissionGridModel
            {
                Id = x.Id,
                AuthorName = x.AuthorName,
                AuthorEmail = x.AuthorEmail,
                Phone = x.Phone,
                Source = x.Source.ToString(),
                Title = x.Title,
                SubmittedAt = x.SubmittedAt,
                Decision = x.Decision.ToString(),
                EditorName = x.EditorName ?? string.Empty,
                DecisionAt = x.DecisionAt,
                AuthorNote = x.AuthorNote,
                EditorNotes = x.EditorNotes,
                FilePath = x.FilePath
            }).ToList();

            dgvSubmissions.DataSource = null;
            dgvSubmissions.DataSource = gridList;

            stlCount.Text = $"Toplam: {_filtered.Count} kay?t";
        }


        private void cmbDecisionFilter_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilter();
        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();
        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            cmbDecisionFilter.SelectedIndex = 0;
            txtSearch.Clear();
        }

        private SubmissionDto? Selected()
        {
            if (dgvSubmissions.CurrentRow?.DataBoundItem is SubmissionGridModel grid)
                return _all.FirstOrDefault(x => x.Id == grid.Id);
            return null;
        }

        private void dgvSubmissions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var item = Selected();
            if (item is null) return;
            using var f = new ViewForm();
            f.LoadSubmission(item);
            f.ShowDialog(this);
        }

        private async void btnNew_Click(object sender, EventArgs e)
        {
            using var f = _sp.GetRequiredService<ApplicationForm>();
            if (f.ShowDialog(this) == DialogResult.OK)
                await RefreshGrid();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            var item = Selected(); if (item is null) return;
            using var f = _sp.GetRequiredService<ApplicationForm>();
            f.LoadSubmission(item);
            if (f.ShowDialog(this) == DialogResult.OK)
                await RefreshGrid();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var item = Selected(); if (item is null) return;
            if (MessageBox.Show("Silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await _service.DeleteAsync(item.Id);
                await RefreshGrid();
            }
        }

        private async void btnDecide_Click(object sender, EventArgs e)
        {
            var item = Selected(); if (item is null) return;
            using var d = _sp.GetRequiredService<DecisionDialog>();
            d.Bind(item);
            if (d.ShowDialog(this) == DialogResult.OK)
            {
                await _service.SetDecisionAsync(item.Id, d.SelectedDecision, d.DecisionNote, d.EditorName);
                await RefreshGrid();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using var f = new SettingsForm();
            f.ShowDialog(this);
        }
    }
}
