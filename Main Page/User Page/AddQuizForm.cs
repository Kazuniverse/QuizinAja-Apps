using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizinAja_Apps.Main_Page.User_Page
{
    public partial class AddQuizForm : Form
    {
        QuizinAjaEntities db = new QuizinAjaEntities();
        public AddQuizForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var qz = quizBindingSource.Current as Quiz;
            var qs = questionBindingSource.Current as Question;

            string ca = "Apa Yah";
            if (radioButton1.Checked == true)
                ca = textBox5.Text;
            else if (radioButton2.Checked == true)
                ca = textBox6.Text;
            else if (radioButton3.Checked == true)
                ca = textBox7.Text;
            else if (radioButton4.Checked == true)
                ca = textBox8.Text;

            if (string.IsNullOrEmpty(ca))
                MessageBox.Show("Please Check At Least 1 Correct Answer!");
            else
                qs.CorrectAnswer = ca;

            db.Question.Add(qs);
            db.Quiz.AddOrUpdate(qz);
            db.SaveChanges();
            OnLoad(null);
        }

        private void AddQuizForm_Load(object sender, EventArgs e)
        {
            questionBindingSource.DataSource = db.Question.ToList();
            dataGridView1.DataSource = questionBindingSource.DataSource;

            quizBindingSource.DataSource = db.Quiz
                .Where(p => p.Name == textBox1.Text)
                .FirstOrDefault();
            quizBindingSource.AddNew();
            questionBindingSource.AddNew();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                var qs = questionBindingSource.Current as Question;

                db.Question.Remove(qs);
                db.SaveChanges();
                OnLoad(null);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var addPage = new AddQuizForm();
            addPage.Show();
            Hide();
        }
    }
}
