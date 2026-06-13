namespace GiftPlanner.Forms
{
    public partial class AddEditPersonForm : Form
    {
        private readonly Person? _existing;

        public AddEditPersonForm(Person? existing)
        {
            _existing = existing;
            InitializeComponent();
            if (_existing != null)
            {
                Text = "Edit Person";
                txtName.Text        = _existing.Name;
                txtEmail.Text       = _existing.Email       ?? "";
                txtBudget.Text      = _existing.Budget.HasValue ? _existing.Budget.Value.ToString("F2") : "";
                txtPreferences.Text = _existing.Preferences ?? "";
                txtNotes.Text       = _existing.Notes       ?? "";
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblError.Text = "Name is required.";
                return;
            }
            decimal? budget = null;
            if (!string.IsNullOrWhiteSpace(txtBudget.Text))
            {
                if (!decimal.TryParse(txtBudget.Text, out decimal b) || b < 0)
                {
                    lblError.Text = "Budget must be a valid positive number.";
                    return;
                }
                budget = b;
            }
            var person = new Person
            {
                Id          = _existing?.Id ?? 0,
                Name        = txtName.Text.Trim(),
                Email       = string.IsNullOrWhiteSpace(txtEmail.Text)       ? null : txtEmail.Text.Trim(),
                Budget      = budget,
                Preferences = string.IsNullOrWhiteSpace(txtPreferences.Text) ? null : txtPreferences.Text.Trim(),
                Notes       = string.IsNullOrWhiteSpace(txtNotes.Text)       ? null : txtNotes.Text.Trim(),
            };
            try
            {
                if (_existing == null) DatabaseHelper.AddPerson(person);
                else                   DatabaseHelper.UpdatePerson(person);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error: {ex.Message}";
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
