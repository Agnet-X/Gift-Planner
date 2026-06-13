namespace GiftPlanner.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                var stats = DatabaseHelper.GetDashboardStats();
                lblPeopleVal.Text      = stats.people.ToString();
                lblGiftsVal.Text       = stats.gifts.ToString();
                lblOccasionsVal.Text   = stats.occasions.ToString();
                lblAssignmentsVal.Text = stats.assignments.ToString();

                lstUpcoming.Items.Clear();
                var upcoming = DatabaseHelper.GetUpcomingOccasions(30);
                if (upcoming.Count == 0)
                    lstUpcoming.Items.Add("No upcoming occasions in the next 30 days.");
                else
                    foreach (var o in upcoming)
                        lstUpcoming.Items.Add($"{o.Date:dd MMM yyyy}   {o.Title,-28} — {o.PersonName} ({o.Type})");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPeople_Click(object sender, EventArgs e)      => new PeopleForm().Show();
        private void btnGifts_Click(object sender, EventArgs e)       => new GiftsForm().Show();
        private void btnOccasions_Click(object sender, EventArgs e)   => new OccasionsForm().Show();
        private void btnSuggestions_Click(object sender, EventArgs e) => new SuggestionsForm().Show();
        private void btnRefresh_Click(object sender, EventArgs e)     => LoadDashboard();
        private void lstUpcoming_DoubleClick(object sender, EventArgs e) => new OccasionsForm().Show();
    }
}
