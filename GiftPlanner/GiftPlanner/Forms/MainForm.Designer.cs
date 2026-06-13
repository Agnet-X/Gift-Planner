namespace GiftPlanner.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnSuggestions = new System.Windows.Forms.Button();
            this.btnOccasions = new System.Windows.Forms.Button();
            this.btnGifts = new System.Windows.Forms.Button();
            this.btnPeople = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lstUpcoming = new System.Windows.Forms.ListBox();
            this.lblUpcomingTitle = new System.Windows.Forms.Label();
            this.pnlStats = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblPeopleVal = new System.Windows.Forms.Label();
            this.lblPeopleTitle = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblGiftsVal = new System.Windows.Forms.Label();
            this.lblGiftsTitle = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblOccasionsVal = new System.Windows.Forms.Label();
            this.lblOccasionsTitle = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblAssignmentsVal = new System.Windows.Forms.Label();
            this.lblAssignmentsTitle = new System.Windows.Forms.Label();
            this.lblOverview = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.SuspendLayout();
            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(920, 60);
            this.pnlHeader.TabIndex = 0;
            // lblAppTitle
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(20, 12);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(180, 32);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "Gift Planner";
            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlSidebar.Controls.Add(this.btnSuggestions);
            this.pnlSidebar.Controls.Add(this.btnOccasions);
            this.pnlSidebar.Controls.Add(this.btnGifts);
            this.pnlSidebar.Controls.Add(this.btnPeople);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 60);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(180, 552);
            this.pnlSidebar.TabIndex = 1;
            // btnDashboard
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(10, 70);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(155, 38);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.Click += new System.EventHandler(this.btnRefresh_Click);
            // btnPeople
            this.btnPeople.BackColor = System.Drawing.Color.Transparent;
            this.btnPeople.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPeople.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPeople.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnPeople.Location = new System.Drawing.Point(10, 115);
            this.btnPeople.Name = "btnPeople";
            this.btnPeople.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnPeople.Size = new System.Drawing.Size(155, 38);
            this.btnPeople.TabIndex = 1;
            this.btnPeople.Text = "People";
            this.btnPeople.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPeople.FlatAppearance.BorderSize = 0;
            this.btnPeople.Click += new System.EventHandler(this.btnPeople_Click);
            // btnGifts
            this.btnGifts.BackColor = System.Drawing.Color.Transparent;
            this.btnGifts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGifts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnGifts.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnGifts.Location = new System.Drawing.Point(10, 160);
            this.btnGifts.Name = "btnGifts";
            this.btnGifts.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnGifts.Size = new System.Drawing.Size(155, 38);
            this.btnGifts.TabIndex = 2;
            this.btnGifts.Text = "Gifts";
            this.btnGifts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGifts.FlatAppearance.BorderSize = 0;
            this.btnGifts.Click += new System.EventHandler(this.btnGifts_Click);
            // btnOccasions
            this.btnOccasions.BackColor = System.Drawing.Color.Transparent;
            this.btnOccasions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOccasions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnOccasions.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnOccasions.Location = new System.Drawing.Point(10, 205);
            this.btnOccasions.Name = "btnOccasions";
            this.btnOccasions.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnOccasions.Size = new System.Drawing.Size(155, 38);
            this.btnOccasions.TabIndex = 3;
            this.btnOccasions.Text = "Occasions";
            this.btnOccasions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOccasions.FlatAppearance.BorderSize = 0;
            this.btnOccasions.Click += new System.EventHandler(this.btnOccasions_Click);
            // btnSuggestions
            this.btnSuggestions.BackColor = System.Drawing.Color.Transparent;
            this.btnSuggestions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuggestions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSuggestions.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnSuggestions.Location = new System.Drawing.Point(10, 250);
            this.btnSuggestions.Name = "btnSuggestions";
            this.btnSuggestions.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSuggestions.Size = new System.Drawing.Size(155, 38);
            this.btnSuggestions.TabIndex = 4;
            this.btnSuggestions.Text = "Suggestions";
            this.btnSuggestions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSuggestions.FlatAppearance.BorderSize = 0;
            this.btnSuggestions.Click += new System.EventHandler(this.btnSuggestions_Click);
            // pnlContent
            this.pnlContent.Controls.Add(this.btnRefresh);
            this.pnlContent.Controls.Add(this.lstUpcoming);
            this.pnlContent.Controls.Add(this.lblUpcomingTitle);
            this.pnlContent.Controls.Add(this.pnlStats);
            this.pnlContent.Controls.Add(this.lblOverview);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(180, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContent.Size = new System.Drawing.Size(740, 552);
            this.pnlContent.TabIndex = 2;
            // lblOverview
            this.lblOverview.AutoSize = true;
            this.lblOverview.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblOverview.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.lblOverview.Location = new System.Drawing.Point(20, 20);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Size = new System.Drawing.Size(120, 30);
            this.lblOverview.TabIndex = 0;
            this.lblOverview.Text = "Overview";
            // pnlStats
            this.pnlStats.AutoSize = true;
            this.pnlStats.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.pnlStats.Location = new System.Drawing.Point(20, 60);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(660, 110);
            this.pnlStats.TabIndex = 1;
            this.pnlStats.WrapContents = false;
            this.pnlStats.Controls.Add(this.pnlCard1);
            this.pnlStats.Controls.Add(this.pnlCard2);
            this.pnlStats.Controls.Add(this.pnlCard3);
            this.pnlStats.Controls.Add(this.pnlCard4);
            // pnlCard1
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Controls.Add(this.lblPeopleVal);
            this.pnlCard1.Controls.Add(this.lblPeopleTitle);
            this.pnlCard1.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(150, 100);
            this.pnlCard1.TabIndex = 0;
            // lblPeopleTitle
            this.lblPeopleTitle.AutoSize = true;
            this.lblPeopleTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPeopleTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblPeopleTitle.Location = new System.Drawing.Point(14, 14);
            this.lblPeopleTitle.Name = "lblPeopleTitle";
            this.lblPeopleTitle.Text = "Total People";
            // lblPeopleVal
            this.lblPeopleVal.AutoSize = true;
            this.lblPeopleVal.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblPeopleVal.ForeColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.lblPeopleVal.Location = new System.Drawing.Point(14, 36);
            this.lblPeopleVal.Name = "lblPeopleVal";
            this.lblPeopleVal.Text = "–";
            // pnlCard2
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Controls.Add(this.lblGiftsVal);
            this.pnlCard2.Controls.Add(this.lblGiftsTitle);
            this.pnlCard2.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(150, 100);
            this.pnlCard2.TabIndex = 1;
            // lblGiftsTitle
            this.lblGiftsTitle.AutoSize = true;
            this.lblGiftsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblGiftsTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblGiftsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblGiftsTitle.Name = "lblGiftsTitle";
            this.lblGiftsTitle.Text = "Total Gifts";
            // lblGiftsVal
            this.lblGiftsVal.AutoSize = true;
            this.lblGiftsVal.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblGiftsVal.ForeColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.lblGiftsVal.Location = new System.Drawing.Point(14, 36);
            this.lblGiftsVal.Name = "lblGiftsVal";
            this.lblGiftsVal.Text = "–";
            // pnlCard3
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Controls.Add(this.lblOccasionsVal);
            this.pnlCard3.Controls.Add(this.lblOccasionsTitle);
            this.pnlCard3.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(150, 100);
            this.pnlCard3.TabIndex = 2;
            // lblOccasionsTitle
            this.lblOccasionsTitle.AutoSize = true;
            this.lblOccasionsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOccasionsTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblOccasionsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblOccasionsTitle.Name = "lblOccasionsTitle";
            this.lblOccasionsTitle.Text = "Total Occasions";
            // lblOccasionsVal
            this.lblOccasionsVal.AutoSize = true;
            this.lblOccasionsVal.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblOccasionsVal.ForeColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.lblOccasionsVal.Location = new System.Drawing.Point(14, 36);
            this.lblOccasionsVal.Name = "lblOccasionsVal";
            this.lblOccasionsVal.Text = "–";
            // pnlCard4
            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.Controls.Add(this.lblAssignmentsVal);
            this.pnlCard4.Controls.Add(this.lblAssignmentsTitle);
            this.pnlCard4.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(150, 100);
            this.pnlCard4.TabIndex = 3;
            // lblAssignmentsTitle
            this.lblAssignmentsTitle.AutoSize = true;
            this.lblAssignmentsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAssignmentsTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblAssignmentsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblAssignmentsTitle.Name = "lblAssignmentsTitle";
            this.lblAssignmentsTitle.Text = "Assignments";
            // lblAssignmentsVal
            this.lblAssignmentsVal.AutoSize = true;
            this.lblAssignmentsVal.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblAssignmentsVal.ForeColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.lblAssignmentsVal.Location = new System.Drawing.Point(14, 36);
            this.lblAssignmentsVal.Name = "lblAssignmentsVal";
            this.lblAssignmentsVal.Text = "–";
            // lblUpcomingTitle
            this.lblUpcomingTitle.AutoSize = true;
            this.lblUpcomingTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUpcomingTitle.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.lblUpcomingTitle.Location = new System.Drawing.Point(20, 185);
            this.lblUpcomingTitle.Name = "lblUpcomingTitle";
            this.lblUpcomingTitle.Text = "Upcoming Occasions (Next 30 Days)";
            // lstUpcoming
            this.lstUpcoming.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstUpcoming.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstUpcoming.Location = new System.Drawing.Point(20, 215);
            this.lstUpcoming.Name = "lstUpcoming";
            this.lstUpcoming.Size = new System.Drawing.Size(680, 200);
            this.lstUpcoming.TabIndex = 3;
            this.lstUpcoming.DoubleClick += new System.EventHandler(this.lstUpcoming_DoubleClick);
            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(20, 430);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 34);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // lblFooter
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.Gray;
            this.lblFooter.Height = 28;
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Text = "Gift Planner v1.0 — Make every occasion special.";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // MainForm
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(920, 640);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(800, 560);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gift Planner — Dashboard";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnPeople;
        private System.Windows.Forms.Button btnGifts;
        private System.Windows.Forms.Button btnOccasions;
        private System.Windows.Forms.Button btnSuggestions;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.FlowLayoutPanel pnlStats;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblPeopleTitle;
        private System.Windows.Forms.Label lblPeopleVal;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblGiftsTitle;
        private System.Windows.Forms.Label lblGiftsVal;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblOccasionsTitle;
        private System.Windows.Forms.Label lblOccasionsVal;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblAssignmentsTitle;
        private System.Windows.Forms.Label lblAssignmentsVal;
        private System.Windows.Forms.Label lblUpcomingTitle;
        private System.Windows.Forms.ListBox lstUpcoming;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblFooter;
    }
}
