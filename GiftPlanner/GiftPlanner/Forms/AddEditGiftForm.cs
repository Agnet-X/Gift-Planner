namespace GiftPlanner.Forms
{
    public partial class AddEditGiftForm : Form
    {
        private readonly Gift? _existing;

        public AddEditGiftForm(Gift? existing)
        {
            _existing = existing;
            InitializeComponent();
            if (_existing != null)
            {
                Text = "Edit Gift";
                txtName.Text        = _existing.Name;
                txtCategory.Text    = _existing.Category;
                txtPrice.Text       = _existing.Price.ToString("F2");
                txtDescription.Text = _existing.Description ?? "";
                txtLink.Text        = _existing.Link        ?? "";
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))     { lblError.Text = "Name is required.";     return; }
            if (string.IsNullOrWhiteSpace(txtCategory.Text)) { lblError.Text = "Category is required."; return; }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            { lblError.Text = "Price must be a valid positive number."; return; }

            var gift = new Gift
            {
                Id          = _existing?.Id ?? 0,
                Name        = txtName.Text.Trim(),
                Category    = txtCategory.Text.Trim(),
                Price       = price,
                Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                Link        = string.IsNullOrWhiteSpace(txtLink.Text)        ? null : txtLink.Text.Trim(),
            };
            try
            {
                if (_existing == null) DatabaseHelper.AddGift(gift);
                else                   DatabaseHelper.UpdateGift(gift);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { lblError.Text = $"Error: {ex.Message}"; }
        }

        private void btnCancel_Click(object sender, EventArgs e) { DialogResult = DialogResult.Cancel; Close(); }

        private void AddEditGiftForm_Load(object sender, EventArgs e)
        {

        }
    }
}
