namespace EditorDesk.App.Forms
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbEditors;
        private System.Windows.Forms.Button btnAddEditor;
        private System.Windows.Forms.Button btnRemoveEditor;
        private System.Windows.Forms.Button btnSaveEditors;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbEditors = new System.Windows.Forms.ComboBox();
            this.btnAddEditor = new System.Windows.Forms.Button();
            this.btnRemoveEditor = new System.Windows.Forms.Button();
            this.btnSaveEditors = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmbEditors
            // 
            this.cmbEditors.FormattingEnabled = true;
            this.cmbEditors.Location = new System.Drawing.Point(20, 20);
            this.cmbEditors.Name = "cmbEditors";
            this.cmbEditors.Size = new System.Drawing.Size(220, 33);
            // 
            // btnAddEditor
            // 
            this.btnAddEditor.Location = new System.Drawing.Point(250, 20);
            this.btnAddEditor.Name = "btnAddEditor";
            this.btnAddEditor.Size = new System.Drawing.Size(80, 33);
            this.btnAddEditor.Text = "Ekle";
            this.btnAddEditor.UseVisualStyleBackColor = true;
            // 
            // btnRemoveEditor
            // 
            this.btnRemoveEditor.Location = new System.Drawing.Point(340, 20);
            this.btnRemoveEditor.Name = "btnRemoveEditor";
            this.btnRemoveEditor.Size = new System.Drawing.Size(80, 33);
            this.btnRemoveEditor.Text = "Sil";
            this.btnRemoveEditor.UseVisualStyleBackColor = true;
            // 
            // btnSaveEditors
            // 
            this.btnSaveEditors.Location = new System.Drawing.Point(20, 65);
            this.btnSaveEditors.Name = "btnSaveEditors";
            this.btnSaveEditors.Size = new System.Drawing.Size(400, 35);
            this.btnSaveEditors.Text = "Kaydet";
            this.btnSaveEditors.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(444, 120);
            this.Controls.Add(this.cmbEditors);
            this.Controls.Add(this.btnAddEditor);
            this.Controls.Add(this.btnRemoveEditor);
            this.Controls.Add(this.btnSaveEditors);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Editör Listesi";
            this.ResumeLayout(false);
        }

        #endregion
    }
}