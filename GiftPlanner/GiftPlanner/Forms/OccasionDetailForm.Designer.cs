namespace GiftPlanner.Forms
{
    partial class OccasionDetailForm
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnChangeStatus = new System.Windows.Forms.Button();
            this.btnAddGift = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiftName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblInfo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 48;
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.TabIndex = 0;
            // lblInfo
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblInfo.Text = "Loading...";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // pnlButtons
            this.pnlButtons.BackColor = System.Drawing.Color.White;
            this.pnlButtons.Controls.Add(this.lblTotal);
            this.pnlButtons.Controls.Add(this.btnRemove);
            this.pnlButtons.Controls.Add(this.btnChangeStatus);
            this.pnlButtons.Controls.Add(this.btnAddGift);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Height = 56;
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.TabIndex = 2;
            // btnAddGift
            this.btnAddGift.BackColor = System.Drawing.Color.FromArgb(198, 40, 100);
            this.btnAddGift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddGift.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAddGift.ForeColor = System.Drawing.Color.White;
            this.btnAddGift.Location = new System.Drawing.Point(12, 11);
            this.btnAddGift.Name = "btnAddGift";
            this.btnAddGift.Size = new System.Drawing.Size(110, 34);
            this.btnAddGift.TabIndex = 0;
            this.btnAddGift.Text = "+ Add Gift";
            this.btnAddGift.FlatAppearance.BorderSize = 0;
            this.btnAddGift.Click += new System.EventHandler(this.btnAddGift_Click);
            // btnChangeStatus
            this.btnChangeStatus.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnChangeStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnChangeStatus.ForeColor = System.Drawing.Color.White;
            this.btnChangeStatus.Location = new System.Drawing.Point(130, 11);
            this.btnChangeStatus.Name = "btnChangeStatus";
            this.btnChangeStatus.Size = new System.Drawing.Size(120, 34);
            this.btnChangeStatus.TabIndex = 1;
            this.btnChangeStatus.Text = "Change Status";
            this.btnChangeStatus.FlatAppearance.BorderSize = 0;
            this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
            // btnRemove
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(258, 11);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(80, 34);
            this.btnRemove.TabIndex = 2;
            this.btnRemove.Text = "Remove";
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.lblTotal.Location = new System.Drawing.Point(360, 18);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Total: $0.00";
            // grid
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.ColumnHeadersHeight = 36;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colGiftName, this.colCategory, this.colPrice, this.colStatus, this.colNotes });
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grid.GridColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.TabIndex = 1;
            // columns
            this.colId.FillWeight = 5F;         this.colId.HeaderText = "ID";         this.colId.Name = "colId";         this.colId.ReadOnly = true;
            this.colGiftName.FillWeight = 30F;  this.colGiftName.HeaderText = "Gift";  this.colGiftName.Name = "colGiftName"; this.colGiftName.ReadOnly = true;
            this.colCategory.FillWeight = 16F;  this.colCategory.HeaderText = "Category"; this.colCategory.Name = "colCategory"; this.colCategory.ReadOnly = true;
            this.colPrice.FillWeight = 13F;     this.colPrice.HeaderText = "Price ($)";   this.colPrice.Name = "colPrice";    this.colPrice.ReadOnly = true;
            this.colStatus.FillWeight = 16F;    this.colStatus.HeaderText = "Status";     this.colStatus.Name = "colStatus";  this.colStatus.ReadOnly = true;
            this.colNotes.FillWeight = 20F;     this.colNotes.HeaderText = "Notes";       this.colNotes.Name = "colNotes";   this.colNotes.ReadOnly = true;
            // OccasionDetailForm
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(700, 420);
            this.Name = "OccasionDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Occasion Detail — Assigned Gifts";
            this.pnlTop.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnAddGift;
        private System.Windows.Forms.Button btnChangeStatus;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiftName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
    }
}
