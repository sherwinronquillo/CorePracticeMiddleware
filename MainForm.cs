using CorePracticeMiddleware.Models;
using CorePracticeMiddleware.Services;
using CorePracticeMiddleware.Utils;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CorePracticeMiddleware
{
    public class MainForm : Form
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        private readonly MigrationService _migrationService;

        private Button btnLoadPatients, btnLoadTreatments, btnValidate, btnAutoFix, btnPreview, btnIngest, btnExportInvalid;
        private DataGridView dgvPatients, dgvTreatments, dgvValidation;
        private TextBox txtLog;
        private Label lblStatus;
        private OpenFileDialog openFile = new OpenFileDialog();
        private BindingList<PatientCsv> patientsBinding = new BindingList<PatientCsv>();
        private BindingList<TreatmentCsv> treatmentsBinding = new BindingList<TreatmentCsv>();
        private BindingList<ValidationIssue> validationBinding = new BindingList<ValidationIssue>();

        public MainForm(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

            // 1) prefer explicit environment variable CPM_CONNECTION
            var env = Environment.GetEnvironmentVariable("CPM_CONNECTION");
            if (!string.IsNullOrWhiteSpace(env))
            {
                _connectionString = env;
            }
            else
            {
                _connectionString = _configuration.GetConnectionString("CorePracticeMiddleware")
                    ?? _configuration["ConnectionStrings:CorePracticeMiddleware"];
            }

            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("Database connection string not found. Set CPM_CONNECTION env var or appsettings.json.");

            _migrationService = new MigrationService(_connectionString);

            Text = "Core Practice Migration (MSSQL) - WinForms (.NET 8)";
            Width = 1200; Height = 800;
            StartPosition = FormStartPosition.CenterScreen;

            InitializeUi();
        }

        private void InitializeUi()
        {
            btnLoadPatients = new Button { Text = "Load Patients CSV", Left = 10, Top = 10, Width = 160, Height = 35 };
            btnLoadTreatments = new Button { Text = "Load Treatments CSV", Left = 180, Top = 10, Width = 160, Height = 35 };
            btnValidate = new Button { Text = "Validate", Left = 350, Top = 10, Width = 100, Height = 35 };
            btnAutoFix = new Button { Text = "Auto-Fix", Left = 460, Top = 10, Width = 100, Height = 35 };
            btnPreview = new Button { Text = "Preview", Left = 570, Top = 10, Width = 100, Height = 35 };
            btnIngest = new Button { Text = "Ingest to MSSQL", Left = 680, Top = 10, Width = 140, Height = 35 };
            btnExportInvalid = new Button { Text = "Export Invalid", Left = 830, Top = 10, Width = 120, Height = 35 };

            Controls.AddRange(new Control[] { btnLoadPatients, btnLoadTreatments, btnValidate, btnAutoFix, btnPreview, btnIngest, btnExportInvalid });

            var tab = new TabControl { Left = 10, Top = 50, Width = ClientSize.Width - 20, Height = ClientSize.Height - 130, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            var t1 = new TabPage("Patients"); var t2 = new TabPage("Treatments"); var t3 = new TabPage("Validation"); var t4 = new TabPage("Log");
            dgvPatients = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvTreatments = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvValidation = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            txtLog = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Both, ReadOnly = true };

            t1.Controls.Add(dgvPatients); t2.Controls.Add(dgvTreatments); t3.Controls.Add(dgvValidation); t4.Controls.Add(txtLog);
            tab.TabPages.AddRange(new[] { t1, t2, t3, t4 });
            Controls.Add(tab);

            lblStatus = new Label { Left = 10, Top = ClientSize.Height - 70, Width = ClientSize.Width - 20, Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(lblStatus);

            dgvPatients.DataSource = patientsBinding;
            dgvTreatments.DataSource = treatmentsBinding;
            dgvValidation.DataSource = validationBinding;

            btnLoadPatients.Click += BtnLoadPatients_Click;
            btnLoadTreatments.Click += BtnLoadTreatments_Click;
            btnValidate.Click += BtnValidate_Click;
            btnAutoFix.Click += BtnAutoFix_Click;
            btnPreview.Click += BtnPreview_Click;
            btnIngest.Click += BtnIngest_Click;
            btnExportInvalid.Click += BtnExportInvalid_Click;
        }

        private void FocusTabContaining(Control ctrl)
        {
            if (ctrl == null) return;

            var tabPage = ctrl.Parent as TabPage;
            if (tabPage != null)
            {
                var tabControl = tabPage.Parent as TabControl;
                if (tabControl != null)
                {
                    tabControl.SelectedTab = tabPage;
                    if (ctrl is DataGridView dgv && dgv.Rows.Count > 0)
                    {
                        dgv.Focus();
                        dgv.CurrentCell = dgv.Rows[0].Cells[0];
                    }
                }
            }
        }

        private void BtnLoadPatients_Click(object sender, EventArgs e)
        {
            openFile.Filter = "CSV|*.csv";
            if (openFile.ShowDialog() != DialogResult.OK) return;
            var list = CsvService.LoadCsv<PatientCsv>(openFile.FileName);
            patientsBinding.Clear();
            foreach (var r in list) patientsBinding.Add(r);
            Log($"Loaded {list.Count} patient rows from {openFile.FileName}");
            UpdateStatus();
            FocusTabContaining(dgvPatients);
        }

        private void BtnLoadTreatments_Click(object sender, EventArgs e)
        {
            openFile.Filter = "CSV|*.csv";
            if (openFile.ShowDialog() != DialogResult.OK) return;
            var list = CsvService.LoadCsv<TreatmentCsv>(openFile.FileName);
            treatmentsBinding.Clear();
            foreach (var r in list) treatmentsBinding.Add(r);
            Log($"Loaded {list.Count} treatment rows from {openFile.FileName}");
            UpdateStatus();
            FocusTabContaining(dgvTreatments);
        }

        private void BtnValidate_Click(object sender, EventArgs e)
        {
            validationBinding.Clear();
            var pIssues = ValidationService.ValidatePatients(patientsBinding.ToList());
            var tIssues = ValidationService.ValidateTreatments(treatmentsBinding.ToList());
            foreach (var v in pIssues) validationBinding.Add(v);
            foreach (var v in tIssues) validationBinding.Add(v);
            Log($"Validation complete. {validationBinding.Count} issues found.");
            UpdateStatus();
            // show validation tab
            var tc = this.Controls.OfType<TabControl>().FirstOrDefault();
            if (tc != null) tc.SelectedIndex = 2;
        }

        private void BtnAutoFix_Click(object sender, EventArgs e)
        {
            int fixes = 0;
            foreach (var p in patientsBinding)
            {
                // Firstname & Lastname trimming
                if (!string.IsNullOrWhiteSpace(p.FirstName))
                {
                    var t = p.FirstName.Trim();
                    if (t != p.FirstName) { p.FirstName = t; fixes++; }
                }
                if (!string.IsNullOrWhiteSpace(p.LastName))
                {
                    var t = p.LastName.Trim();
                    if (t != p.LastName) { p.LastName = t; fixes++; }
                }

                // DOB normalization
                if (!string.IsNullOrWhiteSpace(p.DOB) && ValidationHelpers.TryParseDate(p.DOB, out var dt))
                {
                    var n = dt.ToString("yyyy-MM-dd");
                    if (n != p.DOB) { p.DOB = n; fixes++; }
                }

                if (!string.IsNullOrWhiteSpace(p.MobileNumber))
                {
                    // Remove all non-digit characters
                    var cleaned = Regex.Replace(p.MobileNumber, @"[^\d]", "");

                    if (cleaned != p.MobileNumber)
                    {
                        p.MobileNumber = cleaned;
                        fixes++;
                    }

                    // Optional: mark as still invalid if length is out of range
                    if (!ValidationHelpers.IsPhone(p.MobileNumber))
                    {
                        Log($"Mobile still invalid after auto-fix: {p.MobileNumber}");
                    }
                }
            }
            foreach (var t in treatmentsBinding)
            {
                if (!string.IsNullOrWhiteSpace(t.TreatmentItem))
                {
                    var n = t.TreatmentItem.Trim().ToUpperInvariant();
                    if (n != t.TreatmentItem) { t.TreatmentItem = n; fixes++; }
                }
                if (!string.IsNullOrWhiteSpace(t.Date) && ValidationHelpers.TryParseDate(t.Date, out var dt))
                {
                    var n = dt.ToString("yyyy-MM-dd");
                    if (n != t.Date) { t.Date = n; fixes++; }
                }
                if (!string.IsNullOrWhiteSpace(t.Price) && ValidationHelpers.TryParseDecimal(t.Price, out var dec))
                {
                    var n = dec.ToString("0.00");
                    if (n != t.Price) { t.Price = n; fixes++; }
                }
            }
            dgvPatients.Refresh(); dgvTreatments.Refresh();
            Log($"Auto-Fix applied: {fixes} fixes.");
            UpdateStatus();
        }

        private void BtnPreview_Click(object sender, EventArgs e)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Patients loaded: {patientsBinding.Count}");
            sb.AppendLine($"Treatments loaded: {treatmentsBinding.Count}");
            var groups = treatmentsBinding
                .Where(t => !string.IsNullOrWhiteSpace(t.PatientID))
                .GroupBy(t => new { t.PatientID, Date = ValidationHelpers.TryParseDate(t.Date, out var d) ? d.Date : DateTime.MinValue })
                .Where(g => g.Key.Date != DateTime.MinValue);
            sb.AppendLine($"Potential invoices (patient+date groups): {groups.Count()}");
            txtLog.Text = sb.ToString() + Environment.NewLine + txtLog.Text;
            Log("Preview generated.");
            var tc = this.Controls.OfType<TabControl>().FirstOrDefault();
            if (tc != null) tc.SelectedIndex = 3;
        }

        private void BtnIngest_Click(object sender, EventArgs e)
        {
            try
            {
                var summary = _migrationService.Migrate(
                    patientsBinding.ToList(),
                    treatmentsBinding.ToList(),
                    out var issues
                );

                if (issues.Any())
                {
                    var res = MessageBox.Show($"Validation found {issues.Count} issues. Continue ingest anyway?",
                        "Validation issues", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (res == DialogResult.No) return;
                }

                txtLog.Text = $"Ingest finished. Patients:{summary.PatientsInserted}, Treatments:{summary.TreatmentsInserted}, Invoices:{summary.InvoicesInserted}, Lines:{summary.InvoiceLinesInserted}\r\n" + txtLog.Text;
                Log("Ingest succeeded.");
            }
            catch (Exception ex)
            {
                Log($"Ingest failed: {ex.Message}\r\n{ex.StackTrace}");
                MessageBox.Show($"Ingest failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateStatus();
        }

        private void BtnExportInvalid_Click(object sender, EventArgs e)
        {
            if (!validationBinding.Any())
            {
                MessageBox.Show("No validation issues to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "invalid_rows.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            using var sw = new System.IO.StreamWriter(sfd.FileName);
            sw.WriteLine("RowType,RowIndex,Message,Raw");
            foreach (var v in validationBinding) sw.WriteLine($"\"{v.RowType}\",{v.RowIndex},\"{v.Message}\",\"{v.Raw.Replace("\"", "\"\"")}\"");
            Log($"Exported {validationBinding.Count} invalid rows to {sfd.FileName}");
        }

        private void Log(string msg)
        {
            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}";
            txtLog.Text = line + Environment.NewLine + txtLog.Text;
        }

        private void UpdateStatus()
        {
            lblStatus.Text = $"Patients: {patientsBinding.Count} | Treatments: {treatmentsBinding.Count} | Validation issues: {validationBinding.Count}";
        }
    }
}
