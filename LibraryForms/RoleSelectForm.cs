namespace LibraryForms
{
    public partial class RoleSelectForm : Form
    {
        public RoleSelectForm()
        {
            InitializeComponent();
        }

        private void btnStudent_Click(object? sender, EventArgs e)
        {
            Hide();
            using (var login = new StudentLoginForm()) login.ShowDialog();
            Show();
        }

        private void btnAdmin_Click(object? sender, EventArgs e)
        {
            Hide();
            using (var login = new AdminLoginForm()) login.ShowDialog();
            Show();
        }
    }
}
