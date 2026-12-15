using LibraryBusinessLogic;

namespace LibraryForms
{
    public partial class LoginForm : Form
    {
        AuthenticationLogic auth = new AuthenticationLogic();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (rbAdmin.Checked)
            {
                if (!auth.IsAdminIdCorrect(id)) { MessageBox.Show("Invalid Admin ID."); return; }
                Hide();
                new AdminForm().ShowDialog();
            }
            else
            {
                if (!auth.IsStudentNumberCorrect(id)) { MessageBox.Show("Invalid student number."); return; }
                Hide();
                new StudentForm(id).ShowDialog();
            }
            txtId.Clear();
            Show();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
