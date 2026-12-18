namespace LibraryForms
{
    partial class StudentPortalForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabs = new TabControl();
            tabBorrowed = new TabPage();
            gActive = new DataGridView();
            pnlActive = new Panel();
            lblCount = new Label();
            btnReturn = new Button();
            tabHistory = new TabPage();
            gHistory = new DataGridView();
            pnlHistory = new Panel();
            lblHistory = new Label();
            tabs.SuspendLayout();
            tabBorrowed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gActive).BeginInit();
            pnlActive.SuspendLayout();
            tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gHistory).BeginInit();
            pnlHistory.SuspendLayout();
            SuspendLayout();
            // 
            // tabs
            // 
            tabs.Controls.Add(tabBorrowed);
            tabs.Controls.Add(tabHistory);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 0);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(850, 500);
            tabs.TabIndex = 0;
            tabs.SelectedIndexChanged += tabs_SelectedIndexChanged;
            // 
            // tabBorrowed
            // 
            tabBorrowed.Controls.Add(gActive);
            tabBorrowed.Controls.Add(pnlActive);
            tabBorrowed.Location = new Point(4, 34);
            tabBorrowed.Name = "tabBorrowed";
            tabBorrowed.Size = new Size(842, 462);
            tabBorrowed.TabIndex = 0;
            tabBorrowed.Text = "Borrowed books";
            // 
            // gActive
            // 
            gActive.BackgroundColor = Color.GhostWhite;
            gActive.ColumnHeadersHeight = 34;
            gActive.Dock = DockStyle.Fill;
            gActive.Location = new Point(0, 48);
            gActive.Name = "gActive";
            gActive.RowHeadersWidth = 62;
            gActive.Size = new Size(842, 414);
            gActive.TabIndex = 0;
            // 
            // pnlActive
            // 
            pnlActive.BackColor = Color.Lavender;
            pnlActive.Controls.Add(lblCount);
            pnlActive.Controls.Add(btnReturn);
            pnlActive.Dock = DockStyle.Top;
            pnlActive.Location = new Point(0, 0);
            pnlActive.Name = "pnlActive";
            pnlActive.Size = new Size(842, 48);
            pnlActive.TabIndex = 1;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(10, 15);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(323, 25);
            lblCount.TabIndex = 0;
            lblCount.Text = "You currently have 0 book(s) borrowed.";
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.Purple;
            btnReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.ForeColor = SystemColors.Control;
            btnReturn.Location = new Point(420, 9);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(140, 35);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "Return selected";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // tabHistory
            // 
            tabHistory.Controls.Add(gHistory);
            tabHistory.Controls.Add(pnlHistory);
            tabHistory.Location = new Point(4, 34);
            tabHistory.Name = "tabHistory";
            tabHistory.Size = new Size(842, 462);
            tabHistory.TabIndex = 1;
            tabHistory.Text = "History";
            // 
            // gHistory
            // 
            gHistory.BackgroundColor = Color.GhostWhite;
            gHistory.ColumnHeadersHeight = 34;
            gHistory.Dock = DockStyle.Fill;
            gHistory.Location = new Point(0, 48);
            gHistory.Name = "gHistory";
            gHistory.RowHeadersWidth = 62;
            gHistory.Size = new Size(842, 414);
            gHistory.TabIndex = 0;
            // 
            // pnlHistory
            // 
            pnlHistory.BackColor = Color.Lavender;
            pnlHistory.Controls.Add(lblHistory);
            pnlHistory.Dock = DockStyle.Top;
            pnlHistory.Location = new Point(0, 0);
            pnlHistory.Name = "pnlHistory";
            pnlHistory.Size = new Size(842, 48);
            pnlHistory.TabIndex = 1;
            // 
            // lblHistory
            // 
            lblHistory.AutoSize = true;
            lblHistory.Location = new Point(10, 15);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(303, 25);
            lblHistory.TabIndex = 0;
            lblHistory.Text = "All your past and current borrowings";
            // 
            // StudentPortalForm
            // 
            ClientSize = new Size(850, 500);
            Controls.Add(tabs);
            Name = "StudentPortalForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library - Student Portal";
            Load += StudentPortalForm_Load;
            tabs.ResumeLayout(false);
            tabBorrowed.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gActive).EndInit();
            pnlActive.ResumeLayout(false);
            pnlActive.PerformLayout();
            tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gHistory).EndInit();
            pnlHistory.ResumeLayout(false);
            pnlHistory.PerformLayout();
            ResumeLayout(false);
        }

        private TabControl tabs;
        private TabPage tabBorrowed, tabHistory;
        private DataGridView gActive, gHistory;
        private Panel pnlActive, pnlHistory;
        private Label lblCount, lblHistory;
        private Button btnReturn;
    }
}
