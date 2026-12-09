using System;
using System.Drawing;
using System.Windows.Forms;
using HomeFitPlanner.Core.Algorithms;
using HomeFitPlanner.Core.DataStructures.Matrices;
using HomeFitPlanner.Core.Services;
using HomeFitPlanner.UI.Controls;

namespace HomeFitPlanner.UI.Screens;

/// <summary>
/// Screen 10: Mini Excel, Matrix Manipulation, Web Scraping, Formal Report Generator,
/// Recurrence Solver (Master Theorem / Tree / Substitution) & Unmanaged Heap Pointers.
/// </summary>
public class Screen10_DsaToolsLab : UserControl
{
    private readonly Action<string> _navigateAction;
    private readonly DataManager _dataManager;
    private readonly MiniExcelEngine _excel = new(10, 6);

    private TabControl _tabs = null!;

    // Tab 1: Mini Excel
    private DataGridView _dgvExcel = null!;
    private TextBox _txtFormulaBar = null!;
    private Label _lblSelectedCell = null!;

    // Tab 2: Matrix Manipulation
    private TextBox _txtMatrixOutput = null!;

    // Tab 3: Web Scraper
    private TextBox _txtScrapeUrl = null!;
    private ListView _lvScraped = null!;
    private Label _lblScrapeStatus = null!;

    // Tab 4: Formal Report
    private TextBox _txtFormalReport = null!;

    // Tab 5: Recurrence & Pointer Heap
    private NumericUpDown _numA = null!;
    private NumericUpDown _numB = null!;
    private NumericUpDown _numD = null!;
    private TextBox _txtRecurrenceOut = null!;

    public Screen10_DsaToolsLab(Action<string> navigateAction)
    {
        _navigateAction = navigateAction;
        _dataManager = DataManager.Instance;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Dock = DockStyle.Fill;
        BackColor = UITheme.Background;
        AutoScroll = true;

        var header = new Panel { Location = new Point(24, 14), Size = new Size(950, 44) };
        var lblTitle = new Label
        {
            Text = "Mini Excel, Matrices, Web Scraper, Formal Reports & Recurrence Lab",
            Font = UITheme.HeaderFont,
            ForeColor = UITheme.TextMain,
            Location = new Point(0, 4),
            AutoSize = true
        };
        header.Controls.Add(lblTitle);
        Controls.Add(header);

        _tabs = new TabControl
        {
            Location = new Point(24, 62),
            Size = new Size(950, 535),
            Font = UITheme.SubtitleFont
        };

        BuildMiniExcelTab();
        BuildMatrixTab();
        BuildScraperTab();
        BuildReportTab();
        BuildRecurrenceTab();

        Controls.Add(_tabs);
    }

    private void BuildMiniExcelTab()
    {
        var tab = new TabPage("📊 Mini Excel") { BackColor = Color.White };

        _lblSelectedCell = new Label { Text = "Cell E2 Formula:", Location = new Point(16, 16), AutoSize = true, Font = UITheme.BodyFont };
        _txtFormulaBar = new TextBox { Location = new Point(135, 13), Size = new Size(340, 24), Font = UITheme.BodyFont, Text = "=B2*C2" };

        var btnApply = UITheme.CreatePrimaryButton("Apply Formula", 485, 10, 125, 30);
        btnApply.Click += (s, e) => ApplyFormulaBar();

        var btnLoadPlan = UITheme.CreateSecondaryButton("Load Active Plan", 620, 10, 145, 30);
        btnLoadPlan.Click += (s, e) => LoadPlanIntoExcel();

        _dgvExcel = new DataGridView
        {
            Location = new Point(16, 50),
            Size = new Size(910, 420),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersWidth = 55,
            Font = UITheme.BodyFont
        };
        for (int c = 0; c < _excel.Cols; c++)
        {
            string colName = MiniExcelEngine.GetColumnName(c);
            _dgvExcel.Columns.Add(colName, colName);
            _dgvExcel.Columns[c].Width = c == 0 ? 220 : 125;
        }
        _dgvExcel.Rows.Add(_excel.Rows);
        for (int r = 0; r < _excel.Rows; r++) _dgvExcel.Rows[r].HeaderCell.Value = (r + 1).ToString();

        _dgvExcel.CellClick += (s, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                _lblSelectedCell.Text = $"Cell {MiniExcelEngine.GetAddress(e.RowIndex, e.ColumnIndex)}:";
                _txtFormulaBar.Text = _excel.GetRawCell(e.RowIndex, e.ColumnIndex);
                _txtFormulaBar.Tag = (e.RowIndex, e.ColumnIndex);
            }
        };
        _dgvExcel.CellEndEdit += (s, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string val = _dgvExcel.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";
                _excel.SetCell(e.RowIndex, e.ColumnIndex, val);
                RenderExcelGrid();
            }
        };

        var lblHint = new Label
        {
            Text = "Supports formulas (=B2*C2, =SUM(E2:E6), =AVG(C2:C6), =MIN(...), =MAX(...)) evaluated via two-stack ExpressionEvaluator.",
            Font = UITheme.SmallFont,
            ForeColor = UITheme.TextMuted,
            Location = new Point(16, 476),
            AutoSize = true
        };

        tab.Controls.AddRange(new Control[] { _lblSelectedCell, _txtFormulaBar, btnApply, btnLoadPlan, _dgvExcel, lblHint });
        _tabs.TabPages.Add(tab);
    }

    private void BuildMatrixTab()
    {
        var tab = new TabPage("🧮 Matrix Operations") { BackColor = Color.White };
        var btnCompute = UITheme.CreatePrimaryButton("Compute Weekly Matrix & Transpose", 16, 14, 280, 34);
        btnCompute.Click += (s, e) => RenderMatrixAnalysis();

        _txtMatrixOutput = new TextBox
        {
            Location = new Point(16, 58),
            Size = new Size(910, 425),
            Multiline = true,
            ScrollBars = ScrollBars.Both,
            ReadOnly = true,
            Font = new Font("Consolas", 9.5f),
            BackColor = Color.FromArgb(248, 250, 252)
        };
        tab.Controls.AddRange(new Control[] { btnCompute, _txtMatrixOutput });
        _tabs.TabPages.Add(tab);
    }

    private void BuildScraperTab()
    {
        var tab = new TabPage("🌐 Web Page Scraper") { BackColor = Color.White };
        var lblUrl = new Label { Text = "HTML URL (blank = built-in catalog):", Location = new Point(16, 18), AutoSize = true, Font = UITheme.BodyFont };
        _txtScrapeUrl = new TextBox { Location = new Point(250, 14), Size = new Size(360, 24), Font = UITheme.BodyFont };

        var btnScrape = UITheme.CreatePrimaryButton("Scrape & Import Exercises", 625, 10, 220, 32);
        btnScrape.Click += async (s, e) =>
        {
            var res = await WebScraperService.ScrapeFromUrlOrFallbackAsync(_txtScrapeUrl.Text);
            int imported = WebScraperService.ImportIntoDataManager(_dataManager, res.Items);
            _lvScraped.Items.Clear();
            for (int i = 0; i < res.Items.Count; i++)
            {
                var item = res.Items[i];
                var lvi = new ListViewItem(item.Name);
                lvi.SubItems.Add(item.MuscleGroup);
                lvi.SubItems.Add(item.Difficulty.ToString());
                lvi.SubItems.Add(item.Equipment);
                lvi.SubItems.Add($"{item.Sets}x{item.Reps}");
                lvi.SubItems.Add(item.Tips);
                _lvScraped.Items.Add(lvi);
            }
            _lblScrapeStatus.Text = $"Source: {res.Source} | Extracted: {res.ExtractedCount} | Imported New: {imported}";
        };

        _lvScraped = new ListView
        {
            Location = new Point(16, 52),
            Size = new Size(910, 390),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            Font = UITheme.BodyFont
        };
        _lvScraped.Columns.Add("Exercise Name", 190);
        _lvScraped.Columns.Add("Muscle", 95);
        _lvScraped.Columns.Add("Diff", 50);
        _lvScraped.Columns.Add("Equipment", 125);
        _lvScraped.Columns.Add("Workload", 80);
        _lvScraped.Columns.Add("Scraped Form Tips", 340);

        _lblScrapeStatus = new Label { Text = "Click 'Scrape & Import Exercises' to parse HTML tables with StringSanitizer.", Location = new Point(16, 455), AutoSize = true, Font = UITheme.SmallFont, ForeColor = UITheme.TextMuted };
        tab.Controls.AddRange(new Control[] { lblUrl, _txtScrapeUrl, btnScrape, _lvScraped, _lblScrapeStatus });
        _tabs.TabPages.Add(tab);
    }

    private void BuildReportTab()
    {
        var tab = new TabPage("📄 Formal Report") { BackColor = Color.White };
        var btnGen = UITheme.CreatePrimaryButton("Generate Formal Report", 16, 12, 200, 34);
        btnGen.Click += (s, e) => _txtFormalReport.Text = FormalReportService.GenerateFormalReport(_dataManager);

        var btnSave = UITheme.CreateSecondaryButton("Save Report (.txt)", 230, 12, 170, 34);
        btnSave.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(_txtFormalReport.Text))
                _txtFormalReport.Text = FormalReportService.GenerateFormalReport(_dataManager);
            string path = FormalReportService.SaveReportToFile(_dataManager, _txtFormalReport.Text);
            MessageBox.Show($"Formal report saved to:\n{path}", "Report Exported", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        _txtFormalReport = new TextBox
        {
            Location = new Point(16, 56),
            Size = new Size(910, 428),
            Multiline = true,
            ScrollBars = ScrollBars.Both,
            ReadOnly = true,
            Font = new Font("Consolas", 9f),
            BackColor = Color.FromArgb(248, 250, 252)
        };
        tab.Controls.AddRange(new Control[] { btnGen, btnSave, _txtFormalReport });
        _tabs.TabPages.Add(tab);
    }

    private void BuildRecurrenceTab()
    {
        var tab = new TabPage("📐 Master Theorem & Pointers") { BackColor = Color.White };
        var lblA = new Label { Text = "a (subproblems):", Location = new Point(16, 18), AutoSize = true };
        _numA = new NumericUpDown { Minimum = 1, Maximum = 16, Value = 2, Location = new Point(125, 15), Size = new Size(60, 24) };

        var lblB = new Label { Text = "b (factor):", Location = new Point(200, 18), AutoSize = true };
        _numB = new NumericUpDown { Minimum = 2, Maximum = 16, Value = 2, Location = new Point(275, 15), Size = new Size(60, 24) };

        var lblD = new Label { Text = "d (n^d):", Location = new Point(350, 18), AutoSize = true };
        _numD = new NumericUpDown { Minimum = 0, Maximum = 5, DecimalPlaces = 1, Increment = 0.5m, Value = 1.0m, Location = new Point(410, 15), Size = new Size(65, 24) };

        var btnSolve = UITheme.CreatePrimaryButton("Solve Recurrence + Pointer Telemetry", 495, 10, 290, 34);
        btnSolve.Click += (s, e) => RenderRecurrenceAndPointers();

        _txtRecurrenceOut = new TextBox
        {
            Location = new Point(16, 56),
            Size = new Size(910, 428),
            Multiline = true,
            ScrollBars = ScrollBars.Both,
            ReadOnly = true,
            Font = new Font("Consolas", 9.5f),
            BackColor = Color.FromArgb(248, 250, 252)
        };
        tab.Controls.AddRange(new Control[] { lblA, _numA, lblB, _numB, lblD, _numD, btnSolve, _txtRecurrenceOut });
        _tabs.TabPages.Add(tab);
    }

    public void RefreshData()
    {
        LoadPlanIntoExcel();
        RenderMatrixAnalysis();
        _txtFormalReport.Text = FormalReportService.GenerateFormalReport(_dataManager);
        RenderRecurrenceAndPointers();
    }

    private void LoadPlanIntoExcel()
    {
        _excel.LoadFromWorkoutPlan(_dataManager.CurrentPlan, 0);
        RenderExcelGrid();
    }

    private void ApplyFormulaBar()
    {
        if (_txtFormulaBar.Tag is ValueTuple<int, int> pos)
        {
            _excel.SetCell(pos.Item1, pos.Item2, _txtFormulaBar.Text);
            RenderExcelGrid();
        }
    }

    private void RenderExcelGrid()
    {
        var evaluated = _excel.EvaluateAll();
        for (int r = 0; r < _excel.Rows; r++)
        {
            for (int c = 0; c < _excel.Cols; c++)
            {
                _dgvExcel.Rows[r].Cells[c].Value = evaluated[r, c].DisplayValue;
            }
        }
    }

    private void RenderMatrixAnalysis()
    {
        var m = _dataManager.BuildWeeklyMuscleLoadMatrix();
        var t = m.Transpose();
        var gram = m.Multiply(t); // 7x7 day similarity matrix = M * M^T
        string[] dayLabels = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        string[] muscleLabels = { "Chest", "Back", "Legs", "Glutes", "Shldr", "Arms", "Core", "Full" };

        _txtMatrixOutput.Text =
            "=== WEEKLY MUSCLE-LOAD MATRIX M (7 Days x 8 Muscle Groups, Units = Sets) ===\r\n" +
            m.ToFormattedString(dayLabels, muscleLabels) + "\r\n" +
            "=== TRANSPOSE MATRIX M^T (8 Muscle Groups x 7 Days) ===\r\n" +
            t.ToFormattedString(muscleLabels, dayLabels) + "\r\n" +
            $"=== DAY SIMILARITY MATRIX (M * M^T) | Trace = {gram.Trace():F1} | Symmetric = {gram.IsSymmetric()} ===\r\n" +
            gram.ToFormattedString(dayLabels, dayLabels);
    }

    private void RenderRecurrenceAndPointers()
    {
        var res = ComplexityAnalysis.AnalyzeRecurrence((int)_numA.Value, (int)_numB.Value, (double)_numD.Value, 64);
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Recurrence      : {res.RecurrenceFormula}");
        sb.AppendLine($"Critical Exp    : {res.CriticalExponent}");
        sb.AppendLine($"Master Theorem  : Case {res.MasterCase} => {res.ThetaBound}");
        sb.AppendLine($"Explanation     : {res.MasterTheoremExplanation}");
        sb.AppendLine($"Substitution    : {res.SubstitutionVerification}");
        sb.AppendLine();
        sb.AppendLine("Recursion Tree Levels (n = 64):");
        sb.AppendLine("Level | Nodes | Subproblem Size | Work/Node | Total Level Work");
        for (int i = 0; i < res.TreeLevels.Count; i++)
        {
            var lvl = res.TreeLevels[i];
            sb.AppendLine($"  {lvl.Level,3} | {lvl.NodeCount,5} | {lvl.SubproblemSize,15:F2} | {lvl.WorkPerNode,9:F2} | {lvl.TotalLevelWork,16:F2}");
        }
        sb.AppendLine($"Total Tree Work at n=64: {res.TotalTreeWorkAtN:F2}");
        sb.AppendLine();
        sb.AppendLine("=== UNMANAGED SYSTEM HEAP POINTER TELEMETRY ===");
        var ptrList = _dataManager.ExerciseTelemetryPointerList;
        sb.AppendLine($"PointerLinkedList Head Addr : 0x{ptrList.HeadAddress:X}");
        sb.AppendLine($"Active Nodes / Heap Bytes   : {ptrList.Count} nodes / {ptrList.ActiveHeapBytes} bytes (Allocations={ptrList.TotalAllocations}, Frees={ptrList.TotalDeallocations})");
        _txtRecurrenceOut.Text = sb.ToString();
    }
}
