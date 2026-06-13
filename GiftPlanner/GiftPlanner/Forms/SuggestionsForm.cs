namespace GiftPlanner.Forms
{
    public partial class SuggestionsForm : Form
    {
        private List<Person> people = new List<Person>();

        public SuggestionsForm()
        {
            InitializeComponent();
            LoadPeople();
            LoadCategories();
        }

        private void LoadPeople()
        {
            try
            {
                people = DatabaseHelper.GetPeople();
                cboPerson.Items.Clear();
                cboPerson.Items.Add("(Select a person)");
                foreach (var p in people) cboPerson.Items.Add(p);
                cboPerson.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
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

        private void cboPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPerson.SelectedItem is Person p && p.Budget.HasValue)
                txtBudget.Text = p.Budget.Value.ToString("F2");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBudget.Text) ||
                !decimal.TryParse(txtBudget.Text, out decimal budget) || budget <= 0)
            {
                MessageBox.Show("Please enter a valid budget greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string cat = cboCategory.SelectedIndex > 0 ? cboCategory.SelectedItem?.ToString() ?? "" : "";
                var gifts = DatabaseHelper.GetSuggestedGifts(budget, cat);
                grid.Rows.Clear();
                foreach (var g in gifts)
                    grid.Rows.Add(g.Name, g.Category, $"{g.Price:F2}", g.Description ?? "");
                lblCount.Text = gifts.Count == 0
                    ? $"No gifts found within ${budget:F2}."
                    : $"{gifts.Count} gift(s) found within ${budget:F2} budget.";
                lblCount.ForeColor = gifts.Count == 0 ? Color.OrangeRed : Color.FromArgb(30, 130, 80);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
