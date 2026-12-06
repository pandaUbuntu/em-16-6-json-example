using System;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp17
{
    public partial class Form1 : Form
    {
        User user;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = this.textBoxName.Text.Trim();
                string email = this.textBoxEmail.Text.Trim();
                string password = this.textBoxPassword.Text.Trim();

                if(name.Length == 0 || email.Length == 0 || password.Length == 0)
                    throw new Exception("All fields are required.");

                if (name.Length < 2)
                    throw new Exception("Name must be at least 2 characters long.");

                if (email.Length < 6 || !email.Contains("@") || !email.Contains("."))
                    throw new Exception("Please enter a valid email address.");

                if (password.Length < 8 || !password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit))
                    throw new Exception("Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, and one digit.");

                user = new User(name, email, password);
                this.button2.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (user == null)
                {
                    throw new Exception("User not created. Please create a user first.");
                } else
                {
                    user.AddPost(new Post("Стаття 1", "Якийсь текст"));
                    user.AddPost(new Post("Стаття 2", "Якийсь текст"));
                    user.AddPost(new Post("Стаття 3", "Якийсь текст"));
                    user.AddPost(new Post("Стаття 4", "Якийсь текст"));
                    user.AddPost(new Post("Стаття 5", "Якийсь текст"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (user == null)
                    throw new Exception("User not created. Please create a user first.");

                SaveLoadService.SaveUser(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                user = SaveLoadService.LoadUser();

                this.labelEmail.Text = user.GetEmail();

                foreach (Post post in user.GetPosts())

                {
                    this.richTextBox1.AppendText(post.GetTitle() + Environment.NewLine);
                }

                this.richTextBox1.ScrollToCaret();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
