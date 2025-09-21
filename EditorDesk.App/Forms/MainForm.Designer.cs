namespace EditorDesk.App
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // UI controls
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDecide;
        private System.Windows.Forms.Label lblDecisionFilter;
        private System.Windows.Forms.ComboBox cmbDecisionFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Button btnSettings;

        private System.Windows.Forms.DataGridView dgvSubmissions;

        private System.Windows.Forms.StatusStrip statusMain;
        private System.Windows.Forms.ToolStripStatusLabel stlCount;

        // Grid columns
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAuthorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAuthorEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubmittedAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDecision;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDecisionAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFilePath;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlToolbar = new Panel();
            btnNew = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnDecide = new Button();
            lblDecisionFilter = new Label();
            cmbDecisionFilter = new ComboBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnClearFilters = new Button();
            btnSettings = new Button();
            dgvSubmissions = new DataGridView();
            statusMain = new StatusStrip();
            stlCount = new ToolStripStatusLabel();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubmissions).BeginInit();
            statusMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = SystemColors.Control;
            pnlToolbar.Controls.Add(btnNew);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnDecide);
            pnlToolbar.Controls.Add(lblDecisionFilter);
            pnlToolbar.Controls.Add(cmbDecisionFilter);
            pnlToolbar.Controls.Add(lblSearch);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(btnClearFilters);
            pnlToolbar.Controls.Add(btnSettings);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Margin = new Padding(4);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(10);
            pnlToolbar.Size = new Size(2100, 67);
            pnlToolbar.TabIndex = 1;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(10, 14);
            btnNew.Margin = new Padding(4);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(86, 38);
            btnNew.TabIndex = 0;
            btnNew.Text = "Yeni";
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(106, 14);
            btnEdit.Margin = new Padding(4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 38);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Düzenle";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(223, 14);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(86, 38);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Sil";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnDecide
            // 
            btnDecide.Location = new Point(317, 14);
            btnDecide.Margin = new Padding(4);
            btnDecide.Name = "btnDecide";
            btnDecide.Size = new Size(108, 38);
            btnDecide.TabIndex = 3;
            btnDecide.Text = "Karar Ver";
            btnDecide.Click += btnDecide_Click;
            // 
            // lblDecisionFilter
            // 
            lblDecisionFilter.AutoSize = true;
            lblDecisionFilter.Location = new Point(438, 20);
            lblDecisionFilter.Margin = new Padding(4, 0, 4, 0);
            lblDecisionFilter.Name = "lblDecisionFilter";
            lblDecisionFilter.Size = new Size(66, 30);
            lblDecisionFilter.TabIndex = 4;
            lblDecisionFilter.Text = "Karar:";
            // 
            // cmbDecisionFilter
            // 
            cmbDecisionFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDecisionFilter.Location = new Point(503, 16);
            cmbDecisionFilter.Margin = new Padding(4);
            cmbDecisionFilter.Name = "cmbDecisionFilter";
            cmbDecisionFilter.Size = new Size(167, 38);
            cmbDecisionFilter.TabIndex = 5;
            cmbDecisionFilter.SelectedIndexChanged += cmbDecisionFilter_SelectedIndexChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(678, 20);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(50, 30);
            lblSearch.TabIndex = 6;
            lblSearch.Text = "Ara:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(720, 16);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(287, 35);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Location = new Point(1015, 16);
            btnClearFilters.Margin = new Padding(4);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(121, 38);
            btnClearFilters.TabIndex = 8;
            btnClearFilters.Text = "Temizle";
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // btnSettings
            // 
            btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSettings.Location = new Point(1944, 14);
            btnSettings.Margin = new Padding(4);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(132, 38);
            btnSettings.TabIndex = 9;
            btnSettings.Text = "Ayarlar";
            btnSettings.Click += btnSettings_Click;
            // 
            // dgvSubmissions
            // 
            dgvSubmissions.AllowUserToAddRows = false;
            dgvSubmissions.AllowUserToDeleteRows = false;
            dgvSubmissions.ColumnHeadersHeight = 34;
            dgvSubmissions.Dock = DockStyle.Fill;
            dgvSubmissions.Location = new Point(0, 67);
            dgvSubmissions.Margin = new Padding(4);
            dgvSubmissions.MultiSelect = false;
            dgvSubmissions.Name = "dgvSubmissions";
            dgvSubmissions.ReadOnly = true;
            dgvSubmissions.RowHeadersVisible = false;
            dgvSubmissions.RowHeadersWidth = 62;
            dgvSubmissions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubmissions.Size = new Size(2100, 1006);
            dgvSubmissions.TabIndex = 0;
            dgvSubmissions.CellDoubleClick += dgvSubmissions_CellDoubleClick;
            // 
            // statusMain
            // 
            statusMain.ImageScalingSize = new Size(24, 24);
            statusMain.Items.AddRange(new ToolStripItem[] { stlCount });
            statusMain.Location = new Point(0, 1073);
            statusMain.Name = "statusMain";
            statusMain.Padding = new Padding(1, 0, 17, 0);
            statusMain.Size = new Size(2100, 39);
            statusMain.SizingGrip = false;
            statusMain.TabIndex = 2;
            // 
            // stlCount
            // 
            stlCount.Name = "stlCount";
            stlCount.Size = new Size(151, 30);
            stlCount.Text = "Toplam: 0 kayıt";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2100, 1112);
            Controls.Add(dgvSubmissions);
            Controls.Add(pnlToolbar);
            Controls.Add(statusMain);
            Margin = new Padding(4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Editör Başvuru Paneli";
            Load += MainForm_Load;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubmissions).EndInit();
            statusMain.ResumeLayout(false);
            statusMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
