using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizinAja_Apps.Main_Page.User_Page
{
    public partial class ViewReportForm : Form
    {
        public ViewReportForm()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ViewReportForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //var p = participantBindingSource.Current as Participant;

            //if (e.RowIndex == participantAnswerDataGridViewTextBoxColumn.Index)
            //{
            //    var ans = p.ParticipantAnswer
            //        .Select(o => o.Question.CorrectAnswer)

            //    var percent = p.

            //    e.Value = 
            //}
        }
    }
}
