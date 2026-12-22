using Expense_Tracker.Models;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Expense_Tracker.Forms
{
    public partial class ExpenseForm : Form
    {
        public Expense Expense { get; private set; }
        private readonly bool _isDarkMode;

        public ExpenseForm(DataTable categories, Expense existing = null, bool isDarkMode = false)
        {
            InitializeComponent();
            _isDarkMode = isDarkMode;
            BuildLayout(existing != null);
            cbCategory.DisplayMember = "Name";
            cbCategory.ValueMember = "Id";
            cbCategory.DataSource = categories;
            cbCategory.SelectedIndex = -1;
            cbPaymentMethod.Items.AddRange(new[] { "Cash", "Card", "Bank transfer", "Mobile", "Other" });
            cbPaymentMethod.Text = "Card";

            if (existing != null)
            {
                Expense = existing;
                dtpExpenseDate.Value = existing.ExpenseDate;
                txtAmount.Text = existing.Amount.ToString("0.00", CultureInfo.CurrentCulture);
                txtDescription.Text = existing.Description;
                cbPaymentMethod.Text = existing.PaymentMethod;
                if (existing.CategoryId.HasValue) cbCategory.SelectedValue = existing.CategoryId.Value;
            }
            ThemeManager.Apply(this, ThemePalette.Create(_isDarkMode));
        }

        private void BuildLayout(bool isEdit)
        {
            Text = isEdit ? "Edit transaction" : "Add transaction";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(560, 465);
            Font = new Font("Segoe UI", 9.5F);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(26, 20, 26, 20),
                ColumnCount = 2,
                RowCount = 7,
                Tag = "canvas"
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            for (var i = 0; i < 5; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var heading = new Label
            {
                Text = isEdit ? "Edit transaction" : "New transaction",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Tag = "canvas"
            };
            layout.Controls.Add(heading, 0, 0);
            layout.SetColumnSpan(heading, 2);

            cbCategory = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), Tag = "input" };
            txtDescription = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), MaxLength = 500, Tag = "input" };
            txtAmount = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Tag = "input" };
            cbPaymentMethod = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown, Font = new Font("Segoe UI", 10F), Tag = "input" };
            dtpExpenseDate = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Long, Font = new Font("Segoe UI", 9.5F), Tag = "input" };
            AddField(layout, "Category", cbCategory, 1);
            AddField(layout, "Description", txtDescription, 2);
            AddField(layout, "Amount", txtAmount, 3);
            AddField(layout, "Payment method", cbPaymentMethod, 4);
            AddField(layout, "Date", dtpExpenseDate, 5);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0),
                Tag = "canvas"
            };
            btnSave = new Button { Text = "Save transaction", Width = 142, Height = 38, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Tag = "accent", UseVisualStyleBackColor = false };
            btnSave.Click += btnSave_Click;
            btnCancel = new Button { Text = "Cancel", Width = 88, Height = 38, Font = new Font("Segoe UI", 9F), Tag = "surface", DialogResult = DialogResult.Cancel, UseVisualStyleBackColor = false };
            buttons.Controls.Add(btnSave);
            buttons.Controls.Add(btnCancel);
            layout.Controls.Add(buttons, 0, 6);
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount <= 0)
            {
                MessageBox.Show(this, "Enter an amount greater than zero.", "Check amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                txtAmount.SelectAll();
                return;
            }

            var categoryId = cbCategory.SelectedIndex < 0 ? (int?)null : Convert.ToInt32(cbCategory.SelectedValue);
            Expense = new Expense
            {
                Id = Expense == null ? 0 : Expense.Id,
                ExpenseDate = dtpExpenseDate.Value,
                Amount = amount,
                CategoryId = categoryId,
                Description = txtDescription.Text.Trim(),
                PaymentMethod = cbPaymentMethod.Text.Trim()
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

