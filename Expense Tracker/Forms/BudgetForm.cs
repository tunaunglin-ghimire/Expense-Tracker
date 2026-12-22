using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Expense_Tracker.Forms
{
    public partial class BudgetForm : Form
    {
        private readonly DbHelper _db = new DbHelper();
        private readonly int _year;
        private readonly bool _isDarkMode;

        public BudgetForm(int year, bool isDarkMode = false)
        {
            InitializeComponent();
            _year = year;
            _isDarkMode = isDarkMode;
            BuildLayout();
            for (var month = 1; month <= 12; month++)
                cbMonth.Items.Add(CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month));
            cbMonth.SelectedIndex = DateTime.Now.Year == year ? DateTime.Now.Month - 1 : 0;
            LoadBudget();
            ThemeManager.Apply(this, ThemePalette.Create(_isDarkMode));
        }

        private void BuildLayout()
        {
            Text = "Monthly budget";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(500, 330);
            Font = new Font("Segoe UI", 9.5F);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(28, 22, 28, 22),
                ColumnCount = 2,
                RowCount = 5,
                Tag = "canvas"
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));

            var heading = new Label
            {
                Text = "Set monthly budget",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Tag = "canvas"
            };
            layout.Controls.Add(heading, 0, 0);
            layout.SetColumnSpan(heading, 2);
            cbMonth = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), Tag = "input" };
            cbMonth.SelectedIndexChanged += cbMonth_SelectedIndexChanged;
            numAmount = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Tag = "input" };
            AddField(layout, "Month", cbMonth, 1);
            AddField(layout, "Amount", numAmount, 2);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Tag = "canvas" };
            btnSave = new Button { Text = "Save budget", Width = 124, Height = 38, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Tag = "accent", UseVisualStyleBackColor = false };
            btnSave.Click += btnSave_Click;
            btnCancel = new Button { Text = "Cancel", Width = 85, Height = 38, Font = new Font("Segoe UI", 9F), Tag = "surface", DialogResult = DialogResult.Cancel, UseVisualStyleBackColor = false };
            buttons.Controls.Add(btnSave);
            buttons.Controls.Add(btnCancel);
            layout.Controls.Add(buttons, 0, 4);
            layout.SetColumnSpan(buttons, 2);
            Controls.Add(layout);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private static void AddField(TableLayoutPanel layout, string caption, Control input, int row)
        {
            var label = new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9F), Tag = "muted" };
            input.Margin = new Padding(0, 8, 0, 8);
            layout.Controls.Add(label, 0, row);
            layout.Controls.Add(input, 1, row);
        }

        private void LoadBudget()
        {
            if (cbMonth.SelectedIndex < 0) return;
            var amount = _db.GetBudget(cbMonth.SelectedIndex + 1, _year);
            numAmount.Text = amount > 0 ? amount.ToString("0.00", CultureInfo.CurrentCulture) : string.Empty;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(numAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount < 0)
            {
                MessageBox.Show(this, "Enter a valid budget amount of zero or more.", "Check budget", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numAmount.Focus();
                numAmount.SelectAll();
                return;
            }

            try
            {
                _db.InsertOrUpdateBudget(cbMonth.SelectedIndex + 1, _year, amount);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The budget could not be saved.\n\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBudget();
        }

    }
}



