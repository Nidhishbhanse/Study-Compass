using System;
using System.Windows.Forms;

namespace StudyCompass
{
    public partial class Form1 : Form
    {
        private StudyPlanner planner = new StudyPlanner();
        private int remainingSeconds = 1500;
        public Form1()
        {
            InitializeComponent();
            listTasks.Items.Clear();
            listTasks.DisplayMember = "Title";

            TaskType_CB.Items.Clear();
            TaskType_CB.Items.Add("Assignment");
            TaskType_CB.Items.Add("Study Task");
            TaskType_CB.SelectedIndex = 0;
        }

        //adds a new task to study planner
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (Title_txtbox.Text == "")
            {
                MessageBox.Show("Please enter a task title.");
                return;
            }
            AcademicTask task;

            //it creates an assignment
            if (TaskType_CB.SelectedIndex == 0)
            {
                Assignment assignment = new Assignment();
                assignment.Difficulty = (int)Difficulty_UpDown.Value;
                task = assignment;
            }

            //this creates study task
            else
            {
                StudyTask studyTask = new StudyTask();
                studyTask.Topic = Topic_TextBox.Text;
                task = studyTask;
            }

            //Sets common task properties
            task.Title = Title_txtbox.Text;
            task.DueDate = dtp_DueDate.Value;
            task.Duration = (int)numeric_UpDownDue.Value;

            planner.AddTask(task);
            listTasks.Items.Add(task);

            int completed = planner.GetCompletedCount();
            int total = listTasks.Items.Count + completed;
            Progress_Bar.Value = (completed * 100) / total;

            Title_txtbox.Clear();
            Topic_TextBox.Clear();
        }
        //this marks the selected task as completed

        private void btnMarkCompleted_Click(object sender, EventArgs e)
        {
            if (listTasks.SelectedItem != null)
            {
                AcademicTask task = (AcademicTask)listTasks.SelectedItem;
                task.MarkCompleted();
                listTasks.Items.Remove(task);
                int completed = planner.GetCompletedCount();
                int total = listTasks.Items.Count + completed;
                Progress_Bar.Value = (completed * 100) / total;

                lblProgress.Text = "Completed Tasks: " + planner.GetCompletedCount();
                lblRecommendation.Text = "Next Task: None";
            }
            else
            {
                MessageBox.Show("Please select a task");
            }
        }
        //this recommends incomplete task with highest priority.

        private void btnRecommend_Click(object sender, EventArgs e)
        {
            AcademicTask? nextTask = planner.RecommendNextTask();
            if (nextTask != null)
            {
                lblRecommendation.Text = "Next Task: " + nextTask.Title;
            }

            else
            {
                lblRecommendation.Text = "Next Task: None";
            }

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lblRecommendation_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button_Start_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            remainingSeconds = 1500;
            label_Timer.Text = "25:00";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //Decrease the remaining time every second
            remainingSeconds--;
            int minutes = remainingSeconds / 60;
            int seconds = remainingSeconds % 60;

            label_Timer.Text = minutes.ToString() + ":" + seconds.ToString("00");

            // this stops the timer when the study session finished
            if (remainingSeconds == 0)
            {
                timer1.Stop();
                MessageBox.Show("Focus session completed !");
                remainingSeconds = 1500;
                label_Timer.Text = "25:00";
            }
        }

        private void lblProgress_Click(object sender, EventArgs e)
        {

        }

        private void label_FocusTimer_Click(object sender, EventArgs e)
        {

        }

        private void listTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblHeading_Click(object sender, EventArgs e)
        {

        }

        private void lblTaskTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblMyTasks_Click(object sender, EventArgs e)
        {

        }

        private void Progress_Bar_Click(object sender, EventArgs e)
        {

        }
    }
}
