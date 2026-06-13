namespace GiftPlanner.Forms
{
    public partial class PeopleForm : Form
    {
        private List<Person> people = new List<Person>();

        public PeopleForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                people = DatabaseHelper.GetPeople(txtSearch.Text);
                grid.Rows.Clear();
                foreach (var p in people)
                    grid.Rows.Add(p.Id, p.Name, p.Email ?? "", p.Budget.HasValue ? $"{p.Budget:F2}" : "", p.Preferences ?? "");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading people:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Person? SelectedPerson()
        {
            if (grid.SelectedRows.Count == 0) return null;
            int id = (int)grid.SelectedRows[0].Cells["colId"].Value;
            return people.FirstOrDefault(p => p.Id == id);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadData();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddEditPersonForm(null))
                if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var p = SelectedPerson();
            if (p == null) { MessageBox.Show("Please select a person to edit.", "No Selection"); return; }
            using (var dlg = new AddEditPersonForm(p))
                if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var p = SelectedPerson();
            if (p == null) { MessageBox.Show("Please select a person to delete.", "No Selection"); return; }
            if (MessageBox.Show($"Delete '{p.Name}'?\n\nThis will also delete all their occasions and assignments.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DatabaseHelper.DeletePerson(p.Id); LoadData(); }
            catch (Exception ex) { MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e) => btnEdit_Click(null, EventArgs.Empty);
    }
}
