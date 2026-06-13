namespace GiftPlanner.Forms
{
    public partial class GiftsForm : Form
    {
        private List<Gift> gifts = new List<Gift>();

        public GiftsForm()
        {
            InitializeComponent();
            LoadCategories();
            LoadData();
        }

        private void LoadCategories()
        {
            try
            {
                cboCategory.Items.Clear();
                cboCategory.Items.Add("All Categories");
                foreach (var c in DatabaseHelper.GetGiftCategories()) cboCategory.Items.Add(c);
                cboCategory.SelectedIndex = 0;
            }
            catch { }
        }

        private void LoadData()
        {
            try
            {
                string cat = cboCategory.SelectedIndex > 0 ? cboCategory.SelectedItem?.ToString() ?? "" : "";
                decimal min = decimal.TryParse(txtMinPrice.Text, out decimal mn) ? mn : 0;
                decimal max = decimal.TryParse(txtMaxPrice.Text, out decimal mx) ? mx : decimal.MaxValue;
                gifts = DatabaseHelper.GetGifts(txtSearch.Text, cat, min, max);
                grid.Rows.Clear();
                foreach (var g in gifts)
                    grid.Rows.Add(g.Id, g.Name, g.Category, $"{g.Price:F2}", g.Description ?? "");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading gifts:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Gift? SelectedGift()
        {
            if (grid.SelectedRows.Count == 0) return null;
            int id = (int)grid.SelectedRows[0].Cells["colId"].Value;
            return gifts.FirstOrDefault(g => g.Id == id);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadData();
        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadData();
        private void txtMinPrice_TextChanged(object sender, EventArgs e) => LoadData();
        private void txtMaxPrice_TextChanged(object sender, EventArgs e) => LoadData();
        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e) => btnEdit_Click(null, EventArgs.Empty);

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddEditGiftForm(null))
                if (dlg.ShowDialog() == DialogResult.OK) { LoadCategories(); LoadData(); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var g = SelectedGift();
            if (g == null) { MessageBox.Show("Please select a gift to edit.", "No Selection"); return; }
            using (var dlg = new AddEditGiftForm(g))
                if (dlg.ShowDialog() == DialogResult.OK) { LoadCategories(); LoadData(); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var g = SelectedGift();
            if (g == null) { MessageBox.Show("Please select a gift to delete.", "No Selection"); return; }
            if (MessageBox.Show($"Delete '{g.Name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DatabaseHelper.DeleteGift(g.Id); LoadData(); }
            catch (Exception ex) { MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
