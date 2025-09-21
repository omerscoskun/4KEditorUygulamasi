using System.Windows.Forms;

namespace EditorDesk.App.Forms
{
    partial class DecisionDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.RadioButton rbNone;
        private System.Windows.Forms.RadioButton rbAccepted;
        private System.Windows.Forms.RadioButton rbReviseKabul;
        private System.Windows.Forms.RadioButton rbRevizeRed;
        private System.Windows.Forms.RadioButton rbRejected;
        private System.Windows.Forms.TextBox txtDecisionNote;
        private System.Windows.Forms.ComboBox cmbEditor;
        private System.Windows.Forms.Label lblEditor;
        private System.Windows.Forms.Button btnOk;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblSummary = new Label();
            rbNone = new RadioButton();
            rbAccepted = new RadioButton();
            rbReviseKabul = new RadioButton();
            rbRevizeRed = new RadioButton();
            rbRejected = new RadioButton();
            txtDecisionNote = new TextBox();
            cmbEditor = new ComboBox();
            lblEditor = new Label();
            btnOk = new Button();
            SuspendLayout();
            // 
            // lblSummary
            // 
            lblSummary.Location = new Point(24, 24);
            lblSummary.Margin = new Padding(4, 0, 4, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(480, 29);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "Başvuru Özeti";
            // 
            // rbNone
            // 
            rbNone.Location = new Point(24, 72);
            rbNone.Margin = new Padding(4);
            rbNone.Name = "rbNone";
            rbNone.Size = new Size(96, 29);
            rbNone.TabIndex = 1;
            rbNone.Text = "Boş";
            // 
            // rbAccepted
            // 
            rbAccepted.Location = new Point(132, 72);
            rbAccepted.Margin = new Padding(4);
            rbAccepted.Name = "rbAccepted";
            rbAccepted.Size = new Size(96, 29);
            rbAccepted.TabIndex = 2;
            rbAccepted.Text = "Kabul";
            // 
            // rbReviseKabul
            // 
            rbReviseKabul.Location = new Point(240, 72);
            rbReviseKabul.Margin = new Padding(4);
            rbReviseKabul.Name = "rbReviseKabul";
            rbReviseKabul.Size = new Size(144, 29);
            rbReviseKabul.TabIndex = 3;
            rbReviseKabul.Text = "Revize-Kabul";
            // 
            // rbRevizeRed
            // 
            rbRevizeRed.Location = new Point(396, 72);
            rbRevizeRed.Margin = new Padding(4);
            rbRevizeRed.Name = "rbRevizeRed";
            rbRevizeRed.Size = new Size(144, 29);
            rbRevizeRed.TabIndex = 4;
            rbRevizeRed.Text = "Revize-Red";
            // 
            // rbRejected
            // 
            rbRejected.Location = new Point(552, 72);
            rbRejected.Margin = new Padding(4);
            rbRejected.Name = "rbRejected";
            rbRejected.Size = new Size(96, 29);
            rbRejected.TabIndex = 5;
            rbRejected.Text = "Red";
            // 
            // txtDecisionNote
            // 
            txtDecisionNote.Location = new Point(24, 168);
            txtDecisionNote.Margin = new Padding(4);
            txtDecisionNote.Multiline = true;
            txtDecisionNote.Name = "txtDecisionNote";
            txtDecisionNote.PlaceholderText = "Editör Notu";
            txtDecisionNote.Size = new Size(604, 629);
            txtDecisionNote.TabIndex = 8;
            // 
            // cmbEditor
            // 
            cmbEditor.Location = new Point(156, 120);
            cmbEditor.Margin = new Padding(4);
            cmbEditor.Name = "cmbEditor";
            cmbEditor.Size = new Size(287, 38);
            cmbEditor.TabIndex = 7;
            // 
            // lblEditor
            // 
            lblEditor.Location = new Point(24, 120);
            lblEditor.Margin = new Padding(4, 0, 4, 0);
            lblEditor.Name = "lblEditor";
            lblEditor.Size = new Size(120, 29);
            lblEditor.TabIndex = 6;
            lblEditor.Text = "Editör:";
            // 
            // btnOk
            // 
            btnOk.Location = new Point(508, 805);
            btnOk.Margin = new Padding(4);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(120, 42);
            btnOk.TabIndex = 9;
            btnOk.Text = "Tamam";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // DecisionDialog
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(641, 860);
            Controls.Add(lblSummary);
            Controls.Add(rbNone);
            Controls.Add(rbAccepted);
            Controls.Add(rbReviseKabul);
            Controls.Add(rbRevizeRed);
            Controls.Add(rbRejected);
            Controls.Add(lblEditor);
            Controls.Add(cmbEditor);
            Controls.Add(txtDecisionNote);
            Controls.Add(btnOk);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DecisionDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Karar Ver";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
