namespace GiftPlanner.Forms
{
    public partial class OccasionDetailForm : Form
    {
        private readonly int _occasionId;
        private List<OccasionGift> assignments = new List<OccasionGift>();

        public OccasionDetailForm(int occasionId)
        {
            _occasionId = occasionId;
            InitializeComponent();
            LoadDetails();
        }

        private void LoadDetails()
        {
            try
            {
                var o = DatabaseHelper.GetOccasion(_occasionId);
                if (o == null) { MessageBox.Show("Occasion not found."); Close(); return; }
                lblInfo.Text = $"{o.Title}  |  {o.PersonName}  |  {o.Type}  |  {o.Date:dd MMM yyyy}" +
                               (o.Budget.HasValue ? $"  |  Budget: ${o.Budget:F2}" : "");
                assignments = DatabaseHelper.GetOccasionGifts(_occasionId);
                grid.Rows.Clear();
                decimal total = 0;
                foreach (var ag in assignments)
                {
                    grid.Rows.Add(ag.Id, ag.GiftName, ag.GiftCategory, $"{ag.GiftPrice:F2}", ag.Status, ag.Notes ?? "");
                    total += ag.GiftPrice;
                }
                lblTotal.Text = $"Total: ${total:F2}  |  {assignments.Count} gift(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private OccasionGift? Selected()
        {
            if (grid.SelectedRows.Count == 0) return null;
            int id = (int)grid.SelectedRows[0].Cells["colId"].Value;
            return assignments.FirstOrDefault(a => a.Id == id);
        }

        private void btnAddGift_Click(object sender, EventArgs e)
        {
            var allGifts = DatabaseHelper.GetGifts();
            if (allGifts.Count == 0) { MessageBox.Show("No gifts in catalog. Add gifts first.", "No Gifts"); return; }
            using (var dlg = new SelectGiftDialog(allGifts))
            {
                if (dlg.ShowDialog() != DialogResult.OK || dlg.SelectedGift == null) return;
                DatabaseHelper.AddOccasionGift(_occasionId, dlg.SelectedGift.Id, "Planned", null);
                LoadDetails();
            }
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            var ag = Selected();
            if (ag == null) { MessageBox.Show("Please select a gift assignment.", "No Selection"); return; }
            string[] statuses = { "Planned", "Purchased", "Given" };
            int next = (Array.IndexOf(statuses, ag.Status) + 1) % statuses.Length;
            DatabaseHelper.UpdateOccasionGiftStatus(ag.Id, statuses[next]);
            LoadDetails();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var ag = Selected();
            if (ag == null) { MessageBox.Show("Please select a gift to remove.", "No Selection"); return; }
            if (MessageBox.Show($"Remove '{ag.GiftName}' from this occasion?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            DatabaseHelper.DeleteOccasionGift(ag.Id);
            LoadDetails();
        }
    }

    // ── Simple in-file helper dialog ────────────────────────────────────────
    internal class SelectGiftDialog : Form
    {
        public Gift? SelectedGift { get; private set; }
        private ListBox lstGifts;

        public SelectGiftDialog(List<Gift> gifts)
        {
            Text = "Select a Gift";
            Size = new Size(480, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;

            var lbl = new Label { Text = "Double-click a gift to assign it:", Dock = DockStyle.Top,
                Height = 30, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) };
            lstGifts = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10), IntegralHeight = false };
            foreach (var g in gifts) lstGifts.Items.Add(g);
            lstGifts.DoubleClick += (s, e) => Pick();

            var btnOK = new Button { Text = "Select", Dock = DockStyle.Bottom, Height = 36,
                BackColor = Color.FromArgb(198, 40, 100), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += (s, e) => Pick();

            Controls.Add(lstGifts);
            Controls.Add(lbl);
            Controls.Add(btnOK);
        }

        private void Pick()
        {
            if (lstGifts.SelectedItem is Gift g) { SelectedGift = g; DialogResult = DialogResult.OK; Close(); }
        }
    }
}
