namespace GiftPlanner.Forms
{
    public partial class AddEditOccasionForm : Form
    {
        private readonly Occasion? _existing;

        public AddEditOccasionForm(Occasion? existing)
        {
            _existing = existing;
            InitializeComponent();
            LoadPeople();
            if (_existing != null)
            {
                Text = "Edit Occasion";
                txtTitle.Text  = _existing.Title;
                cboType.Text   = _existing.Type;
                dtpDate.Value  = _existing.Date;
                txtBudget.Text = _existing.Budget.HasValue ? _existing.Budget.Value.ToString("F2") : "";
                txtNotes.Text  = _existing.Notes ?? "";
                // select person
                foreach (var item in cboPerson.Items)
                    if (item is Person p && p.Id == _existing.PersonId)
                    { cboPerson.SelectedItem = item; break; }
            }
        }

        private void LoadPeople()
        {
            try
            {
                cboPerson.Items.Clear();
                cboPerson.Items.Add("(Select a person)");
                foreach (var p in DatabaseHelper.GetPeople()) cboPerson.Items.Add(p);
                cboPerson.SelectedIndex = 0;
            }
            catch { }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!(cboPerson.SelectedItem is Person person)) { lblError.Text = "Please select a person."; return; }
            if (string.IsNullOrWhiteSpace(txtTitle.Text))  { lblError.Text = "Title is required."; return; }
            if (string.IsNullOrWhiteSpace(cboType.Text))   { lblError.Text = "Type is required."; return; }

            decimal? budget = null;
            if (!string.IsNullOrWhiteSpace(txtBudget.Text))
            {
                if (!decimal.TryParse(txtBudget.Text, out decimal b) || b < 0)
                { lblError.Text = "Budget must be a valid positive number."; return; }
                budget = b;
            }
            var occasion = new Occasion
            {
                Id       = _existing?.Id ?? 0,
                PersonId = person.Id,
                Title    = txtTitle.Text.Trim(),
                Type     = cboType.Text.Trim(),
                Date     = dtpDate.Value,
                Budget   = budget,
                Notes    = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim(),
            };
            try
            {
                if (_existing == null) DatabaseHelper.AddOccasion(occasion);
                else                   DatabaseHelper.UpdateOccasion(occasion);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { lblError.Text = $"Error: {ex.Message}"; }
        }

        private void btnCancel_Click(object sender, EventArgs e) { DialogResult = DialogResult.Cancel; Close(); }
    }
}
