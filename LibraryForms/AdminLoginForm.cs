using LibraryBusinessLogic;

namespace LibraryForms
{
    public partial class AdminLoginForm : Form
    {
        AuthenticationLogic auth = new AuthenticationLogic();

        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (!auth.IsAdminIdCorrect(id))
            {
                MessageBox.Show("Invalid Admin ID.");
                return;
            }
            Hide();
            using (var portal = new AdminPortalForm()) portal.ShowDialog();
            Close();
        }

        private void btnBack_Click(object? sender, EventArgs e) => Close();

        private void lblPrompt_Click(object sender, EventArgs e)
        {

        }
    }
}
