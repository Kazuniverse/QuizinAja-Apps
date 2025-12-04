using QuizinAja_Apps.Main_Page.User_Page;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizinAja_Apps.Main_Page
{
    public partial class UserDashboard : Form
    {
        QuizinAjaEntities db = new QuizinAjaEntities();
        public UserDashboard()
        {
            InitializeComponent();
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            label2.Text = Session.Name;
            quizBindingSource.DataSource = db.Quiz.ToList();
            dataGridView1.DataSource = quizBindingSource.DataSource;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var addPage = new AddQuizForm();
            addPage.Show();
            Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var viewPage = new ViewReportForm();
            viewPage.Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Session.UID = 0;
            Session.Name = "[No Name]";

            var loginPage = new LoginForm();
            loginPage.Show();
            Hide();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var q = dataGridView1.Rows[e.RowIndex].DataBoundItem as Quiz;

            if (e.ColumnIndex == questionDataGridViewTextBoxColumn.Index)
                e.Value = q.Question.Count();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                var qs = dataGridView1.Rows[e.RowIndex].DataBoundItem as Quiz;

                string name = qs.Name;

                db.Quiz.Remove(qs);
                db.SaveChanges();
                OnLoad(null);
            }
        }
    }
}
