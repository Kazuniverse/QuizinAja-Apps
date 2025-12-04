using QuizinAja_Apps.Main_Page;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizinAja_Apps
{
    public partial class LoginForm : Form
    {
        QuizinAjaEntities db = new QuizinAjaEntities();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var user = db.User
                .Where(u => u.Username == textBox1.Text)
                .FirstOrDefault();

            var valid = user != null && textBox2.Text == user.Password;

            if (!valid)
            {
                MessageBox.Show("Invalid Data!");
                OnLoad(null);
            }

            Session.UID = user.ID;
            Session.Name = user.Username;
            var UD = new UserDashboard();
            UD.Show();
            Hide();
        }
    }
}
