using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EditorDesk.App.Forms
{
    public partial class SettingsForm : Form
    {
        private const string EditorsFile = "editors.json";
        private List<string> _editors = new();

        public SettingsForm()
        {
            InitializeComponent();
            LoadEditors();
            btnAddEditor.Click += btnAddEditor_Click;
            btnRemoveEditor.Click += btnRemoveEditor_Click;
            btnSaveEditors.Click += btnSaveEditors_Click;
        }

        private void LoadEditors()
        {
            if (File.Exists(EditorsFile))
            {
                var json = File.ReadAllText(EditorsFile);
                _editors = JsonSerializer.Deserialize<List<string>>(json) ?? new();
            }
            cmbEditors.Items.Clear();
            cmbEditors.Items.AddRange(_editors.ToArray());
        }

        private void btnAddEditor_Click(object? sender, EventArgs e)
        {
            var name = cmbEditors.Text.Trim();
            if (!string.IsNullOrWhiteSpace(name) && !_editors.Contains(name))
            {
                _editors.Add(name);
                cmbEditors.Items.Add(name);
                cmbEditors.Text = string.Empty;
            }
        }

        private void btnRemoveEditor_Click(object? sender, EventArgs e)
        {
            var name = cmbEditors.Text.Trim();
            if (_editors.Remove(name))
            {
                cmbEditors.Items.Remove(name);
                cmbEditors.Text = string.Empty;
            }
        }

        private void btnSaveEditors_Click(object? sender, EventArgs e)
        {
            File.WriteAllText(EditorsFile, JsonSerializer.Serialize(_editors));
            MessageBox.Show("Editör listesi kaydedildi.");
        }

        public static List<string> GetEditors()
        {
            if (File.Exists(EditorsFile))
            {
                var json = File.ReadAllText(EditorsFile);
                return JsonSerializer.Deserialize<List<string>>(json) ?? new();
            }
            return new List<string>();
        }
    }
}
