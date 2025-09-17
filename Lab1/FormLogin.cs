using Lab1;

namespace lab1
{
    public partial class FormLogin : Form
    {
        private readonly Service.AuthService _authService = new Service.AuthService();
        public FormLogin()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Будь ласка, введіть логін та пароль", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            User autenthificatedUser = _authService.Authentificate(login, password);
            if (autenthificatedUser != null)
            {
                MessageBox.Show($"Вхід успішний! Ласкаво просимо, {autenthificatedUser.Name} ({autenthificatedUser.Role}) ");
                switch (autenthificatedUser.Role)
                {
                    case UserRole.Admin:
                        AdminForm adminForm = new AdminForm();
                        adminForm.Show();
                        this.Hide();
                        break;
                    case UserRole.Moderator:
                        ModeratorForm moderatorForm = new ModeratorForm();
                        moderatorForm.Show();
                        this.Hide();
                        break;
                    case UserRole.Organizer:
                        OrganizerForm organizerForm = new OrganizerForm();
                        organizerForm.Show();
                        this.Hide();
                        break;
                    case UserRole.User:
                        UserForm userForm = new UserForm();
                        userForm.Show();
                        this.Hide();
                        break;
                    default:
                        MessageBox.Show("Невідома роль користувача.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }

            }
            else
            {
                MessageBox.Show("Невірний логін або пароль.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
