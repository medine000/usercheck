using Microsoft.VisualBasic.ApplicationServices;

namespace UserCheck
{
    public partial class Form1 : Form
    {
        public static List<User> users = new List<User>();

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            
            foreach (User user in users)
            {
                if (user.Username == username && user.Password == password)
                {
                    MessageBox.Show("Login successful!");
                    return;
                }
            }

            MessageBox.Show("User not found!");
        }
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
