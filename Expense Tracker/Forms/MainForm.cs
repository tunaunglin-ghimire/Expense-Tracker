using Expense_Tracker.Models;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Expense_Tracker.Forms
{
    public partial class MainForm : Form
    {
        private readonly DbHelper _db = new DbHelper();
        private bool _isDarkMode;
        private DataTable _categories;

        public MainForm()
        {
            InitializeComponent();
            BuildLayout();
            _isDarkMode = Properties.Settings.Default.IsDarkMode;
            ApplyTheme();
        }

        private void BuildLayout()
        {
            Text = "BlueLedger | Expense tracker";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1140, 720);
            ClientSize = new Size(1440, 920);
            Font = new Font("Segoe UI", 9F);

            rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent,
                Tag = "canvas"
            };
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(rootLayout);

            BuildHeader();
            BuildSummaryCards();
            BuildFilters();
            BuildDashboard();
        }

        private void BuildHeader()
        {
            headerPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 10),
                Tag = "header"
            };
            headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            var titleStack = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Tag = "header" };
            titleStack.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            titleStack.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            lblTitle = new Label
            {
                Text = "BlueLedger",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft,
                Tag = "header"
            };
            lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM d, yyyy"),
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                TextAlign = ContentAlignment.TopLeft,
                Tag = "muted"
            };
            titleStack.Controls.Add(lblTitle, 0, 0);
            titleStack.Controls.Add(lblDate, 0, 1);

            headerActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 17, 0, 0),
                Tag = "header"
            };
            btnTheme = MakeButton("Dark mode", "surface", 108);
            btnTheme.Click += btnTheme_Click;
            btnHeaderBudget = MakeButton("Set budget", "surface", 112);
            btnHeaderBudget.Click += btnAddBudget_Click;
            btnHeaderAdd = MakeButton("+ Add expense", "accent", 132);
            btnHeaderAdd.Click += btnAdd_Click;
            headerActions.Controls.Add(btnTheme);
            headerActions.Controls.Add(btnHeaderBudget);
            headerActions.Controls.Add(btnHeaderAdd);

            headerPanel.Controls.Add(titleStack, 0, 0);
            headerPanel.Controls.Add(headerActions, 1, 0);
            rootLayout.Controls.Add(headerPanel, 0, 0);
        }

        private void BuildSummaryCards()
        {
            summaryLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 12),
                Tag = "canvas"
            };
            for (var i = 0; i < 4; i++)
                summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            summaryLayout.Controls.Add(CreateMetricCard("MONTHLY BUDGET", "$0.00", "Your plan for this month", out lblBudgetValue, out lblBudgetHint), 0, 0);
            summaryLayout.Controls.Add(CreateMetricCard("SPENT THIS MONTH", "$0.00", "Current month activity", out lblSpentValue, out lblSpentHint), 1, 0);
            summaryLayout.Controls.Add(CreateMetricCard("REMAINING", "$0.00", "Available in this budget", out lblRemainingValue, out lblRemainingHint), 2, 0);
            summaryLayout.Controls.Add(CreateMetricCard("TRANSACTIONS", "0", "In the selected view", out lblCountValue, out lblCountHint), 3, 0);
            rootLayout.Controls.Add(summaryLayout, 0, 1);
        }

        private Panel CreateMetricCard(string title, string value, string hint, out Label valueLabel, out Label hintLabel)
        {
            var card = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(16, 10, 12, 8), Tag = "surface" };
            var accentBar = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = Color.FromArgb(39, 111, 181), Tag = "accent" };
            var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12, 0, 0, 0), Tag = "surface" };
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            var titleLabel = new Label { Text = title, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Tag = "muted" };
            valueLabel = new Label { Text = value, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 20F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Tag = "surface" };
            hintLabel = new Label { Text = hint, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5F), TextAlign = ContentAlignment.MiddleLeft, Tag = "muted" };
            content.Controls.Add(titleLabel, 0, 0);
            content.Controls.Add(valueLabel, 0, 1);
            content.Controls.Add(hintLabel, 0, 2);
            card.Controls.Add(content);
            card.Controls.Add(accentBar);
            return card;
        }

        private void BuildFilters()
        {
            filtersPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(0, 3, 0, 0),
                Tag = "canvas"
            };

            cboYear = MakeCombo(94);
            cboMonth = MakeCombo(125);
            cboCategory = MakeCombo(142);
            txtSearch = new TextBox { Width = 190, Height = 31, Font = new Font("Segoe UI", 9.5F), BorderStyle = BorderStyle.FixedSingle, Tag = "input" };
            filtersPanel.Controls.Add(CreateFilterBlock("YEAR", cboYear, 104));
            filtersPanel.Controls.Add(CreateFilterBlock("MONTH", cboMonth, 137));
            filtersPanel.Controls.Add(CreateFilterBlock("CATEGORY", cboCategory, 154));
            filtersPanel.Controls.Add(CreateFilterBlock("SEARCH", txtSearch, 202));

            btnEdit = MakeButton("Edit selected", "surface", 85);
            btnEdit.Margin = new Padding(0, 22, 8, 0);
            btnEdit.Click += btnEdit_Click;
            btnDelete = MakeButton("Delete", "danger", 70);
            btnDelete.Margin = new Padding(0, 22, 8, 0);
            btnDelete.Click += btnDelete_Click;
            btnApplyFilters = MakeButton("Apply", "accent", 72);
            btnApplyFilters.Margin = new Padding(4, 22, 8, 0);
            btnApplyFilters.Click += btnFilter_Click;
            btnClearFilters = MakeButton("Reset", "surface", 72);
            btnClearFilters.Margin = new Padding(0, 22, 8, 0);
            btnClearFilters.Click += btnClearFilter_Click;
            btnExportCsv = MakeButton("Export CSV", "surface", 94);
            btnExportCsv.Margin = new Padding(0, 22, 0, 0);
            btnExportCsv.Click += btnExportCsv_Click;
            filtersPanel.Controls.Add(btnEdit);
            filtersPanel.Controls.Add(btnDelete);
            filtersPanel.Controls.Add(btnApplyFilters);
            filtersPanel.Controls.Add(btnClearFilters);
            filtersPanel.Controls.Add(btnExportCsv);
            rootLayout.Controls.Add(filtersPanel, 0, 2);
        }

        private Control CreateFilterBlock(string caption, Control input, int width)
        {
            var block = new TableLayoutPanel { Width = width, Height = 58, ColumnCount = 1, RowCount = 2, Margin = new Padding(0, 0, 12, 0), Tag = "canvas" };
            block.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            block.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            var label = new Label { Text = caption, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8F, FontStyle.Bold), Tag = "muted" };
            input.Dock = DockStyle.Fill;
            block.Controls.Add(label, 0, 0);
            block.Controls.Add(input, 0, 1);
            return block;
        }

        private void BuildDashboard()
        {
            dashboardLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0),
                Tag = "canvas"
            };
            dashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
            dashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

            var tableSection = CreateSection("Recent transactions", out lblTableCount);
            dgvExpenses = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 38,
                RowTemplate = { Height = 40 },
                EnableHeadersVisualStyles = false,
                BackgroundColor = Color.White,
                Tag = "surface"
            };
            dgvExpenses.CellDoubleClick += dgvExpenses_CellDoubleClick;
            tableSection.Controls.Add(dgvExpenses, 0, 1);
            dashboardLayout.Controls.Add(tableSection, 0, 0);
            dashboardLayout.SetRowSpan(tableSection, 2);

            var categorySection = CreateSection("Spending by category");
            chartSpending = CreateChart();
            categorySection.Controls.Add(chartSpending, 0, 1);
            dashboardLayout.Controls.Add(categorySection, 1, 0);

            var budgetSection = CreateSection("Budget vs. spending");
            chartBudgetComparison = CreateChart();
            budgetSection.Controls.Add(chartBudgetComparison, 0, 1);
            dashboardLayout.Controls.Add(budgetSection, 1, 1);
            rootLayout.Controls.Add(dashboardLayout, 0, 3);
        }

        private TableLayoutPanel CreateSection(string title, out Label countLabel)
        {
            var section = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(14, 8, 14, 12),
                Margin = new Padding(0, 0, 12, 12),
                Tag = "surface"
            };
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            section.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var heading = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Tag = "surface" };
            heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            var titleLabel = new Label { Text = title, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Tag = "surface" };
            countLabel = new Label { Text = string.Empty, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5F), TextAlign = ContentAlignment.MiddleRight, Tag = "muted" };
            heading.Controls.Add(titleLabel, 0, 0);
            heading.Controls.Add(countLabel, 1, 0);
            section.Controls.Add(heading, 0, 0);
            return section;
        }

        private TableLayoutPanel CreateSection(string title)
        {
            return CreateSection(title, out _);
        }

        private Chart CreateChart()
        {
            var chart = new Chart { Dock = DockStyle.Fill, BackColor = Color.White, BorderlineDashStyle = ChartDashStyle.Solid, BorderlineWidth = 0, Tag = "surface" };
            var area = new ChartArea("MainArea")
            {
                BackColor = Color.White,
                BorderColor = Color.Transparent,
                BorderWidth = 0
            };
            chart.ChartAreas.Add(area);
            chart.Legends.Add(new Legend("Legend1") { Docking = Docking.Right, Alignment = StringAlignment.Center, Font = new Font("Segoe UI", 8F), IsTextAutoFit = false });
            return chart;
        }

        private ComboBox MakeCombo(int width)
        {
            return new ComboBox
            {
                Width = width,
                Height = 31,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                IntegralHeight = false,
                Tag = "input"
            };
        }

        private Button MakeButton(string text, string role, int width)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = 37,
                Margin = new Padding(0, 0, 9, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Tag = role,
                UseVisualStyleBackColor = false
            };
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            cboYear.Items.Clear();
            for (var year = DateTime.Now.Year - 5; year <= DateTime.Now.Year + 1; year++)
                cboYear.Items.Add(year);
            cboYear.SelectedItem = DateTime.Now.Year;

            cboMonth.Items.Clear();
            cboMonth.Items.Add("All months");
            for (var month = 1; month <= 12; month++)
                cboMonth.Items.Add(CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month));
            cboMonth.SelectedIndex = 0;

            try
            {
                LoadCategories();
                RefreshDashboard();
                LoadExpenses();
            }
            catch (Exception ex)
            {
                btnHeaderAdd.Enabled = false;
                btnHeaderBudget.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                btnApplyFilters.Enabled = false;
                btnClearFilters.Enabled = false;
                btnExportCsv.Enabled = false;
                MessageBox.Show(this,
                    "BlueLedger could not load its data. Check the ExpenseDb connection in App.config and confirm the database tables are available.\n\n" + ex.Message,
                    "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            _categories = _db.GetCategories();
            cboCategory.Items.Clear();
            cboCategory.Items.Add("All categories");
            foreach (DataRow row in _categories.Rows)
                cboCategory.Items.Add(Convert.ToString(row["Name"]));
            cboCategory.SelectedIndex = 0;
        }

        private void LoadExpenses()
        {
            var year = Convert.ToInt32(cboYear.SelectedItem);
            int? month = cboMonth.SelectedIndex <= 0 ? (int?)null : cboMonth.SelectedIndex;
            int? categoryId = cboCategory.SelectedIndex <= 0 ? (int?)null : Convert.ToInt32(_categories.Rows[cboCategory.SelectedIndex - 1]["Id"]);
            var table = _db.GetExpenses(year, month, categoryId, txtSearch.Text);
            dgvExpenses.DataSource = table;
            ConfigureExpenseGrid();
            lblTableCount.Text = table.Rows.Count == 1 ? "1 transaction" : table.Rows.Count.ToString("N0") + " transactions";
            lblCountValue.Text = table.Rows.Count.ToString("N0");
            lblCountHint.Text = month.HasValue
                ? CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month.Value) + " " + year
                : "Across " + year;
            UpdateCategoryChart(table);
            LoadBudgetChart(year);
        }

        private void ConfigureExpenseGrid()
        {
            if (dgvExpenses.Columns.Count == 0) return;
            if (dgvExpenses.Columns.Contains("Id")) dgvExpenses.Columns["Id"].Visible = false;
            if (dgvExpenses.Columns.Contains("CategoryId")) dgvExpenses.Columns["CategoryId"].Visible = false;
            if (dgvExpenses.Columns.Contains("ExpenseDate"))
            {
                dgvExpenses.Columns["ExpenseDate"].HeaderText = "Date";
                dgvExpenses.Columns["ExpenseDate"].FillWeight = 25;
                dgvExpenses.Columns["ExpenseDate"].DefaultCellStyle.Format = "MMM d, yyyy";
            }
            if (dgvExpenses.Columns.Contains("Amount"))
            {
                dgvExpenses.Columns["Amount"].HeaderText = "Amount";
                dgvExpenses.Columns["Amount"].FillWeight = 22;
                dgvExpenses.Columns["Amount"].DefaultCellStyle.Format = "C2";
                dgvExpenses.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvExpenses.Columns.Contains("CategoryName"))
            {
                dgvExpenses.Columns["CategoryName"].HeaderText = "Category";
                dgvExpenses.Columns["CategoryName"].FillWeight = 24;
            }
            if (dgvExpenses.Columns.Contains("Description"))
            {
                dgvExpenses.Columns["Description"].HeaderText = "Description";
                dgvExpenses.Columns["Description"].FillWeight = 36;
            }
            if (dgvExpenses.Columns.Contains("PaymentMethod"))
            {
                dgvExpenses.Columns["PaymentMethod"].HeaderText = "Payment";
                dgvExpenses.Columns["PaymentMethod"].FillWeight = 22;
            }
            ApplyGridTheme();
        }

        private void ApplyGridTheme()
        {
            if (dgvExpenses == null) return;
            var palette = ThemePalette.Create(_isDarkMode);
            dgvExpenses.BackgroundColor = palette.Surface;
            dgvExpenses.GridColor = palette.Border;
            dgvExpenses.DefaultCellStyle.BackColor = palette.Surface;
            dgvExpenses.DefaultCellStyle.ForeColor = palette.Text;
            dgvExpenses.DefaultCellStyle.SelectionBackColor = _isDarkMode ? Color.FromArgb(45, 88, 128) : Color.FromArgb(218, 235, 252);
            dgvExpenses.DefaultCellStyle.SelectionForeColor = palette.Text;
            dgvExpenses.AlternatingRowsDefaultCellStyle.BackColor = palette.SurfaceAlt;
            dgvExpenses.AlternatingRowsDefaultCellStyle.ForeColor = palette.Text;
            dgvExpenses.ColumnHeadersDefaultCellStyle.BackColor = palette.SurfaceAlt;
            dgvExpenses.ColumnHeadersDefaultCellStyle.ForeColor = palette.Muted;
            dgvExpenses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        }

        private void RefreshDashboard()
        {
            var now = DateTime.Now;
            var budget = _db.GetBudget(now.Month, now.Year);
            var spent = _db.GetMonthlySpent(now.Month, now.Year);
            var remaining = budget - spent;
            var currency = CultureInfo.CurrentCulture;
            lblBudgetValue.Text = budget.ToString("C2", currency);
            lblSpentValue.Text = spent.ToString("C2", currency);
            lblRemainingValue.Text = remaining.ToString("C2", currency);
            lblBudgetHint.Text = now.ToString("MMMM yyyy");
            lblSpentHint.Text = budget > 0 ? (spent / budget * 100m).ToString("N0") + "% of budget used" : "No budget set yet";
            lblRemainingHint.Text = remaining < 0 ? "Over budget by " + Math.Abs(remaining).ToString("C2", currency) : "Available in this budget";
            var palette = ThemePalette.Create(_isDarkMode);
            lblRemainingValue.ForeColor = remaining < 0 ? palette.Danger : palette.Success;
        }

        private void UpdateCategoryChart(DataTable table)
        {
            chartSpending.Series.Clear();
            chartSpending.Legends.Clear();
            var legend = new Legend("Categories") { Docking = Docking.Right, Alignment = StringAlignment.Center, Font = new Font("Segoe UI", 8F), IsTextAutoFit = false };
            legend.ForeColor = ThemePalette.Create(_isDarkMode).Text;
            legend.BackColor = ThemePalette.Create(_isDarkMode).Surface;
            chartSpending.Legends.Add(legend);
            var series = new Series("Spending") { ChartType = SeriesChartType.Doughnut, ChartArea = "MainArea", Legend = "Categories", BorderWidth = 2, BorderColor = ThemePalette.Create(_isDarkMode).Surface };
            series["DoughnutRadius"] = "62";
            series["PieLabelStyle"] = "Disabled";
            series.IsValueShownAsLabel = false;
            chartSpending.Series.Add(series);

            var groups = table.AsEnumerable()
                .GroupBy(row => Convert.ToString(row["CategoryName"]))
                .Select(group => new { Category = group.Key, Total = group.Sum(row => row.Field<decimal>("Amount")) })
                .OrderByDescending(group => group.Total)
                .ToList();

            chartSpending.Titles.Clear();
            if (groups.Count == 0)
            {
                chartSpending.Titles.Add(new Title("No spending in this view")
                {
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = ThemePalette.Create(_isDarkMode).Muted
                });
            }

            var colors = _isDarkMode
                ? new[] { Color.FromArgb(83, 168, 226), Color.FromArgb(97, 195, 173), Color.FromArgb(155, 134, 225), Color.FromArgb(240, 173, 96), Color.FromArgb(230, 114, 137), Color.FromArgb(87, 198, 211) }
                : new[] { Color.FromArgb(43, 119, 183), Color.FromArgb(56, 163, 145), Color.FromArgb(118, 111, 201), Color.FromArgb(225, 153, 70), Color.FromArgb(207, 92, 112), Color.FromArgb(53, 169, 187) };
            for (var i = 0; i < groups.Count; i++)
            {
                var pointIndex = series.Points.AddXY(groups[i].Category, groups[i].Total);
                var point = series.Points[pointIndex];
                point.Color = colors[i % colors.Length];
                point.LegendText = groups[i].Category + "  " + groups[i].Total.ToString("C2");
                point.ToolTip = groups[i].Category + ": " + groups[i].Total.ToString("C2");
            }
            chartSpending.Invalidate();
        }

        private void LoadBudgetChart(int year)
        {
            var data = _db.GetBudgetVsExpenses(year);
            chartBudgetComparison.Series.Clear();
            var palette = ThemePalette.Create(_isDarkMode);
            var budgets = new Series("Budget") { ChartType = SeriesChartType.Column, ChartArea = "MainArea", Color = _isDarkMode ? Color.FromArgb(83, 112, 148) : Color.FromArgb(190, 211, 234), BorderWidth = 0 };
            var spent = new Series("Spent") { ChartType = SeriesChartType.Column, ChartArea = "MainArea", Color = palette.Accent, BorderWidth = 0 };
            foreach (DataRow row in data.Rows)
            {
                var monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Convert.ToInt32(row["Month"]));
                var budget = Convert.ToDecimal(row["Budget"]);
                var amountSpent = Convert.ToDecimal(row["Spent"]);
                budgets.Points.AddXY(monthName, budget);
                var pointIndex = spent.Points.AddXY(monthName, amountSpent);
                spent.Points[pointIndex].Color = budget > 0 && amountSpent > budget ? palette.Danger : palette.Accent;
                spent.Points[pointIndex].ToolTip = monthName + ": " + amountSpent.ToString("C2");
            }
            chartBudgetComparison.Series.Add(budgets);
            chartBudgetComparison.Series.Add(spent);
            chartBudgetComparison.ChartAreas["MainArea"].AxisY.LabelStyle.Format = "C0";
            chartBudgetComparison.ChartAreas["MainArea"].AxisY.IsStartedFromZero = true;
            chartBudgetComparison.ChartAreas["MainArea"].AxisX.MajorGrid.Enabled = false;
            chartBudgetComparison.Legends.Clear();
            chartBudgetComparison.Legends.Add(new Legend("BudgetLegend")
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 8F),
                IsTextAutoFit = false,
                ForeColor = palette.Text,
                BackColor = palette.Surface
            });
            foreach (var series in chartBudgetComparison.Series) series.Legend = "BudgetLegend";
            chartBudgetComparison.Invalidate();
        }

        private Expense GetSelectedExpense()
        {
            if (dgvExpenses.CurrentRow == null || !(dgvExpenses.CurrentRow.DataBoundItem is DataRowView view)) return null;
            var row = view.Row;
            return new Expense
            {
                Id = Convert.ToInt32(row["Id"]),
                ExpenseDate = Convert.ToDateTime(row["ExpenseDate"]),
                Amount = Convert.ToDecimal(row["Amount"]),
                CategoryId = row["CategoryId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["CategoryId"]),
                CategoryName = Convert.ToString(row["CategoryName"]),
                Description = row["Description"] == DBNull.Value ? string.Empty : Convert.ToString(row["Description"]),
                PaymentMethod = row["PaymentMethod"] == DBNull.Value ? string.Empty : Convert.ToString(row["PaymentMethod"])
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new ExpenseForm(_categories, null, _isDarkMode))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                RunDatabaseAction(() => _db.InsertExpense(form.Expense));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedExpense();
            if (selected == null)
            {
                MessageBox.Show(this, "Choose a transaction first.", "Edit transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var form = new ExpenseForm(_categories, selected, _isDarkMode))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                form.Expense.Id = selected.Id;
                RunDatabaseAction(() => _db.UpdateExpense(form.Expense));
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedExpense();
            if (selected == null)
            {
                MessageBox.Show(this, "Choose a transaction first.", "Delete transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(this, "Delete this transaction?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            RunDatabaseAction(() => _db.DeleteExpense(selected.Id));
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                LoadExpenses();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cboYear.SelectedItem = DateTime.Now.Year;
            cboMonth.SelectedIndex = 0;
            cboCategory.SelectedIndex = 0;
            txtSearch.Clear();
            try
            {
                LoadExpenses();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnAddBudget_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new BudgetForm(DateTime.Now.Year, _isDarkMode))
                {
                    if (form.ShowDialog(this) != DialogResult.OK) return;
                    RefreshDashboard();
                    LoadExpenses();
                }
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            _isDarkMode = !_isDarkMode;
            Properties.Settings.Default.IsDarkMode = _isDarkMode;
            Properties.Settings.Default.Save();
            ApplyTheme();
            btnTheme.Text = _isDarkMode ? "Light mode" : "Dark mode";
            try
            {
                if (dgvExpenses.DataSource != null) LoadExpenses();
                RefreshDashboard();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void ApplyTheme()
        {
            var palette = ThemePalette.Create(_isDarkMode);
            ThemeManager.Apply(this, palette);
            if (dgvExpenses != null) ApplyGridTheme();
            if (btnTheme != null) btnTheme.Text = _isDarkMode ? "Light mode" : "Dark mode";
            if (chartSpending != null) chartSpending.Invalidate();
            if (chartBudgetComparison != null) chartBudgetComparison.Invalidate();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.Rows.Count == 0)
            {
                MessageBox.Show(this, "There are no transactions to export in this view.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var dialog = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = "BlueLedger-transactions-" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                DefaultExt = "csv",
                AddExtension = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var visibleColumns = dgvExpenses.Columns.Cast<DataGridViewColumn>().Where(column => column.Visible).ToList();
                    using (var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                    {
                        writer.WriteLine(string.Join(",", visibleColumns.Select(column => EscapeCsv(column.HeaderText))));
                        foreach (DataGridViewRow row in dgvExpenses.Rows)
                            writer.WriteLine(string.Join(",", visibleColumns.Select(column => EscapeCsv(Convert.ToString(row.Cells[column.Name].FormattedValue)))));
                    }
                    MessageBox.Show(this, "CSV export saved.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "The CSV file could not be saved.\n\n" + ex.Message, "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscapeCsv(string value)
        {
            value = value ?? string.Empty;
            return value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
                ? "\"" + value.Replace("\"", "\"\"") + "\""
                : value;
        }

        private void RunDatabaseAction(Action action)
        {
            try
            {
                action();
                RefreshDashboard();
                LoadExpenses();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void ShowDatabaseError(Exception exception)
        {
            MessageBox.Show(this, "The change could not be saved or loaded.\n\n" + exception.Message,
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvExpenses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, EventArgs.Empty);
        }
    }
}

