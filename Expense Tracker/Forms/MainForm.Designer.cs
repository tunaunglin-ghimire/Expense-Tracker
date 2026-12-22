namespace Expense_Tracker.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.TableLayoutPanel headerPanel;
        private System.Windows.Forms.FlowLayoutPanel headerActions;
        private System.Windows.Forms.TableLayoutPanel summaryLayout;
        private System.Windows.Forms.FlowLayoutPanel filtersPanel;
        private System.Windows.Forms.TableLayoutPanel dashboardLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblBudgetValue;
        private System.Windows.Forms.Label lblBudgetHint;
        private System.Windows.Forms.Label lblSpentValue;
        private System.Windows.Forms.Label lblSpentHint;
        private System.Windows.Forms.Label lblRemainingValue;
        private System.Windows.Forms.Label lblRemainingHint;
        private System.Windows.Forms.Label lblCountValue;
        private System.Windows.Forms.Label lblCountHint;
        private System.Windows.Forms.Label lblTableCount;
        private System.Windows.Forms.ComboBox cboYear;
        private System.Windows.Forms.ComboBox cboMonth;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnTheme;
        private System.Windows.Forms.Button btnHeaderBudget;
        private System.Windows.Forms.Button btnHeaderAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnApplyFilters;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.DataGridView dgvExpenses;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSpending;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBudgetComparison;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Name = "MainForm";
            Text = "BlueLedger";
            Load += MainForm_Load;
            ResumeLayout(false);
        }
    }
}
