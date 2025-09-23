namespace EditorDesk.App.Forms
{
    partial class ApplicationForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblAuthorName;
        private System.Windows.Forms.TextBox txtAuthorName;
        private System.Windows.Forms.Label lblAuthorEmail;
        private System.Windows.Forms.TextBox txtAuthorEmail;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnBrowseFile;
        private System.Windows.Forms.Button btnOpenFile;
        private System.Windows.Forms.Label lblSubmittedAt;
        private System.Windows.Forms.Label lblSubmittedAtValue;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblIdValue;
        private System.Windows.Forms.Label lblAuthorNote;
        private System.Windows.Forms.TextBox txtAuthorNote;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblKaynak;
        private System.Windows.Forms.ComboBox cmbKaynak;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblAuthorName = new Label();
            txtAuthorName = new TextBox();
            lblAuthorEmail = new Label();
            txtAuthorEmail = new TextBox();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblFile = new Label();
            txtFilePath = new TextBox();
            btnBrowseFile = new Button();
            btnOpenFile = new Button();
            lblSubmittedAt = new Label();
            lblSubmittedAtValue = new Label();
            lblId = new Label();
            lblIdValue = new Label();
            lblAuthorNote = new Label();
            txtAuthorNote = new TextBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            SuspendLayout();
            // 
            // lblAuthorName
            // 
            lblAuthorName.Location = new Point(29, 28);
            lblAuthorName.Margin = new Padding(4, 0, 4, 0);
            lblAuthorName.Name = "lblAuthorName";
            lblAuthorName.Size = new Size(120, 29);
            lblAuthorName.TabIndex = 0;
            lblAuthorName.Text = "Yazar Adı:";
            lblAuthorName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAuthorName.Location = new Point(157, 24);
            txtAuthorName.Margin = new Padding(4);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(666, 35);
            txtAuthorName.TabIndex = 0;
            // 
            // lblAuthorEmail
            // 
            lblAuthorEmail.Location = new Point(29, 110);
            lblAuthorEmail.Margin = new Padding(4, 0, 4, 0);
            lblAuthorEmail.Name = "lblAuthorEmail";
            lblAuthorEmail.Size = new Size(120, 29);
            lblAuthorEmail.TabIndex = 1;
            lblAuthorEmail.Text = "E-posta:";
            lblAuthorEmail.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtAuthorEmail
            // 
            txtAuthorEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAuthorEmail.Location = new Point(157, 110);
            txtAuthorEmail.Margin = new Padding(4);
            txtAuthorEmail.Name = "txtAuthorEmail";
            txtAuthorEmail.Size = new Size(666, 35);
            txtAuthorEmail.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 71);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(149, 29);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Eser Başlığı:";
            lblTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtTitle
            // 
            txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTitle.Location = new Point(157, 67);
            txtTitle.Margin = new Padding(4);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(666, 35);
            txtTitle.TabIndex = 1;
            // 
            // lblFile
            // 
            lblFile.Location = new Point(16, 242);
            lblFile.Margin = new Padding(4, 0, 4, 0);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(133, 29);
            lblFile.TabIndex = 3;
            lblFile.Text = "Başvuru Tipi:";
            lblFile.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtFilePath
            // 
            txtFilePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFilePath.Location = new Point(157, 196);
            txtFilePath.Margin = new Padding(4);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(666, 35);
            txtFilePath.TabIndex = 4;
            // 
            // btnBrowseFile
            // 
            btnBrowseFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseFile.Location = new Point(835, 196);
            btnBrowseFile.Margin = new Padding(4);
            btnBrowseFile.Name = "btnBrowseFile";
            btnBrowseFile.Size = new Size(48, 42);
            btnBrowseFile.TabIndex = 4;
            btnBrowseFile.Text = "...";
            btnBrowseFile.Click += btnBrowseFile_Click;
            // 
            // btnOpenFile
            // 
            btnOpenFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenFile.Enabled = false;
            btnOpenFile.Location = new Point(889, 196);
            btnOpenFile.Margin = new Padding(4);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(66, 42);
            btnOpenFile.TabIndex = 6;
            btnOpenFile.Text = "Aç";
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // lblSubmittedAt
            // 
            lblSubmittedAt.Location = new Point(25, 289);
            lblSubmittedAt.Margin = new Padding(4, 0, 4, 0);
            lblSubmittedAt.Name = "lblSubmittedAt";
            lblSubmittedAt.Size = new Size(120, 29);
            lblSubmittedAt.TabIndex = 7;
            lblSubmittedAt.Text = "Gönderim:";
            lblSubmittedAt.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubmittedAtValue
            // 
            lblSubmittedAtValue.Location = new Point(157, 288);
            lblSubmittedAtValue.Margin = new Padding(4, 0, 4, 0);
            lblSubmittedAtValue.Name = "lblSubmittedAtValue";
            lblSubmittedAtValue.Size = new Size(240, 29);
            lblSubmittedAtValue.TabIndex = 8;
            lblSubmittedAtValue.Text = "—";
            // 
            // lblId
            // 
            lblId.Location = new Point(404, 288);
            lblId.Margin = new Padding(4, 0, 4, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(48, 29);
            lblId.TabIndex = 9;
            lblId.Text = "Id:";
            lblId.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblIdValue
            // 
            lblIdValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblIdValue.Location = new Point(765, 288);
            lblIdValue.Margin = new Padding(4, 0, 4, 0);
            lblIdValue.Name = "lblIdValue";
            lblIdValue.Size = new Size(186, 29);
            lblIdValue.TabIndex = 10;
            lblIdValue.Text = "—";
            // 
            // lblAuthorNote
            // 
            lblAuthorNote.Location = new Point(25, 336);
            lblAuthorNote.Margin = new Padding(4, 0, 4, 0);
            lblAuthorNote.Name = "lblAuthorNote";
            lblAuthorNote.Size = new Size(120, 29);
            lblAuthorNote.TabIndex = 11;
            lblAuthorNote.Text = "Yazar Notu:";
            lblAuthorNote.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtAuthorNote
            // 
            txtAuthorNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAuthorNote.Location = new Point(157, 336);
            txtAuthorNote.Margin = new Padding(4);
            txtAuthorNote.Multiline = true;
            txtAuthorNote.Name = "txtAuthorNote";
            txtAuthorNote.ScrollBars = ScrollBars.Vertical;
            txtAuthorNote.Size = new Size(798, 329);
            txtAuthorNote.TabIndex = 6;
            // 
            // lblNotes
            // 
            lblNotes.Location = new Point(-36, 693);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(181, 29);
            lblNotes.TabIndex = 11;
            lblNotes.Text = "Editör Notu:";
            lblNotes.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtNotes
            // 
            txtNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNotes.Location = new Point(157, 693);
            txtNotes.Margin = new Padding(4);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(798, 329);
            txtNotes.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(739, 1042);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(102, 36);
            btnSave.TabIndex = 7;
            btnSave.Text = "Kaydet";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(853, 1042);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(102, 36);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "İptal";
            // 
            // lblPhone
            // 
            lblPhone.Location = new Point(29, 153);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(120, 29);
            lblPhone.TabIndex = 12;
            lblPhone.Text = "Telefon No:";
            lblPhone.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.Location = new Point(157, 153);
            txtPhone.Margin = new Padding(4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(666, 35);
            txtPhone.TabIndex = 3;
            // 
            // lblKaynak
            // 
            lblKaynak.Location = new Point(29, 196);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(120, 29);
            lblKaynak.TabIndex = 14;
            lblKaynak.Text = "Kaynak:";
            lblKaynak.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbKaynak
            // 
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.Items.AddRange(new object[] { "Belirtilmemis", "Gmail", "Whatsapp" });
            cmbKaynak.Location = new Point(157, 238);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(200, 38);
            cmbKaynak.TabIndex = 5;
            // 
            // ApplicationForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(979, 1091);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblAuthorName);
            Controls.Add(txtAuthorName);
            Controls.Add(lblAuthorEmail);
            Controls.Add(txtAuthorEmail);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblFile);
            Controls.Add(txtFilePath);
            Controls.Add(btnBrowseFile);
            Controls.Add(btnOpenFile);
            Controls.Add(lblSubmittedAt);
            Controls.Add(lblSubmittedAtValue);
            Controls.Add(lblId);
            Controls.Add(lblIdValue);
            Controls.Add(lblAuthorNote);
            Controls.Add(txtAuthorNote);
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(lblKaynak);
            Controls.Add(cmbKaynak);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ApplicationForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Başvuru";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
