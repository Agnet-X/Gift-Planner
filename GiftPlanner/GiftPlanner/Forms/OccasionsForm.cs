namespace GiftPlanner.Forms
{
    public partial class OccasionsForm : Form
    {
        private List<Occasion> occasions = new List<Occasion>();

        public OccasionsForm()
        {
            InitializeComponent();
            LoadPeople();
            LoadData();
        }

        private void LoadPeople()
        {
            try
            {
                cboPerson.Items.Clear();
                cboPerson.Items.Add("All People");
                foreach (var p in DatabaseHelper.GetPeople()) cboPerson.Items.Add(p);
                cboPerson.SelectedIndex = 0;
            }
            catch { }
        }

        private void LoadData()
        {
            try
            {
                int pid = cboPerson.SelectedIndex > 0 && cboPerson.SelectedItem is Person p ? p.Id : 0;
                string type = cboType.SelectedIndex > 0 ? cboType.SelectedItem?.ToString() ?? "" : "";
                occasions = DatabaseHelper.GetOccasions(pid, type);
                grid.Rows.Clear();
                foreach (var o in occasions)
                    grid.Rows.Add(o.Id, o.Title, o.PersonName, o.Type, o.Date.ToString("dd MMM yyyy"),
                                  o.Budget.HasValue ? $"{o.Budget:F2}" : "");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading occasions:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Occasion? Selected()
        {
            if (grid.SelectedRows.Count == 0) return null;
            int id = (int)grid.SelectedRows[0].Cells["colId"].Value;
            return occasions.FirstOrDefault(o => o.Id == id);
        }

        private void cboPerson_SelectedIndexChanged(object sender, EventArgs e) => LoadData();
        private void cboType_SelectedIndexChanged(object sender, EventArgs e) => LoadData();
        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e) => btnDetail_Click(null, EventArgs.Empty);

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddEditOccasionForm(null))
                if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var o = Selected();
            if (o == null) { MessageBox.Show("Please select an occasion to edit.", "No Selection"); return; }
            using (var dlg = new AddEditOccasionForm(o))
                if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var o = Selected();
            if (o == null) { MessageBox.Show("Please select an occasion to delete.", "No Selection"); return; }
            if (MessageBox.Show($"Delete '{o.Title}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DatabaseHelper.DeleteOccasion(o.Id); LoadData(); }
            catch (Exception ex) { MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            var o = Selected();
            if (o == null) { MessageBox.Show("Please select an occasion to view.", "No Selection"); return; }
            new OccasionDetailForm(o.Id).Show();
        }
    }
}
