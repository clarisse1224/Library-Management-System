using LibraryBusinessLogic;

namespace LibraryForms
{
    public partial class StudentLoginForm : Form
    {
        AuthenticationLogic auth = new AuthenticationLogic();

        public StudentLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (!auth.IsStudentNumberCorrect(id))
            {
                MessageBox.Show("Invalid student number.");
                return;
            }
            Hide();
            using (var portal = new StudentPortalForm(id)) portal.ShowDialog();
            Close();
        }

        private void btnBack_Click(object? sender, EventArgs e) => Close();

        private void lblPrompt_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
