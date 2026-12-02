namespace StudyCompass
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeading = new Label();
            lblMyTasks = new Label();
            listTasks = new ListBox();
            btnAddTask = new Button();
            btnMarkCompleted = new Button();
            btnRecommend = new Button();
            lblProgress = new Label();
            lblRecommendation = new Label();
            lblTaskTitle = new Label();
            txtTitle = new TextBox();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.MidnightBlue;
            lblHeading.Location = new Point(20, 15);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(359, 65);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "StudyCompass";
            // 
            // lblMyTasks
            // 
            lblMyTasks.AutoSize = true;
            lblMyTasks.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMyTasks.ForeColor = Color.MidnightBlue;
            lblMyTasks.Location = new Point(220, 100);
            lblMyTasks.Name = "lblMyTasks";
            lblMyTasks.Size = new Size(156, 45);
            lblMyTasks.TabIndex = 1;
            lblMyTasks.Text = "My Tasks";
            // 
            // listTasks
            // 
            listTasks.BackColor = Color.White;
            listTasks.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listTasks.FormattingEnabled = true;
            listTasks.IntegralHeight = false;
            listTasks.Location = new Point(220, 150);
            listTasks.Name = "listTasks";
            listTasks.Size = new Size(480, 230);
            listTasks.TabIndex = 2;
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.MidnightBlue;
            btnAddTask.FlatStyle = FlatStyle.Flat;
            btnAddTask.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTask.ForeColor = Color.White;
            btnAddTask.Location = new Point(220, 400);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(220, 45);
            btnAddTask.TabIndex = 3;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = false;
            // 
            // btnMarkCompleted
            // 
            btnMarkCompleted.BackColor = Color.SeaGreen;
            btnMarkCompleted.FlatStyle = FlatStyle.Flat;
            btnMarkCompleted.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMarkCompleted.ForeColor = Color.White;
            btnMarkCompleted.Location = new Point(460, 400);
            btnMarkCompleted.Name = "btnMarkCompleted";
            btnMarkCompleted.Size = new Size(240, 45);
            btnMarkCompleted.TabIndex = 4;
            btnMarkCompleted.Text = "Mark Completed";
            btnMarkCompleted.UseVisualStyleBackColor = false;
            // 
            // btnRecommend
            // 
            btnRecommend.BackColor = Color.SteelBlue;
            btnRecommend.FlatStyle = FlatStyle.Flat;
            btnRecommend.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecommend.ForeColor = Color.White;
            btnRecommend.Location = new Point(220, 460);
            btnRecommend.Name = "btnRecommend";
            btnRecommend.Size = new Size(480, 45);
            btnRecommend.TabIndex = 5;
            btnRecommend.Text = "Recommend Next Task";
            btnRecommend.UseVisualStyleBackColor = false;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProgress.ForeColor = Color.SeaGreen;
            lblProgress.Location = new Point(730, 150);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(233, 32);
            lblProgress.TabIndex = 6;
            lblProgress.Text = "Completed Tasks: 0";
            // 
            // lblRecommendation
            // 
            lblRecommendation.AutoSize = true;
            lblRecommendation.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecommendation.ForeColor = Color.MidnightBlue;
            lblRecommendation.Location = new Point(730, 210);
            lblRecommendation.Name = "lblRecommendation";
            lblRecommendation.Size = new Size(182, 30);
            lblRecommendation.TabIndex = 7;
            lblRecommendation.Text = "Next Task: None";
            // 
            // lblTaskTitle
            // 
            lblTaskTitle.AutoSize = true;
            lblTaskTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaskTitle.ForeColor = Color.MidnightBlue;
            lblTaskTitle.Location = new Point(20, 100);
            lblTaskTitle.Name = "lblTaskTitle";
            lblTaskTitle.Size = new Size(102, 28);
            lblTaskTitle.TabIndex = 8;
            lblTaskTitle.Text = "Task Title";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(20, 140);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(180, 34);
            txtTitle.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1078, 594);
            Controls.Add(txtTitle);
            Controls.Add(lblTaskTitle);
            Controls.Add(lblRecommendation);
            Controls.Add(lblProgress);
            Controls.Add(btnRecommend);
            Controls.Add(btnMarkCompleted);
            Controls.Add(btnAddTask);
            Controls.Add(listTasks);
            Controls.Add(lblMyTasks);
            Controls.Add(lblHeading);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudyCompass";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label lblMyTasks;
        private ListBox listTasks;
        private Button btnAddTask;
        private Button btnMarkCompleted;
        private Button btnRecommend;
        private Label lblProgress;
        private Label lblRecommendation;
        private Label lblTaskTitle;
        private TextBox txtTitle;
    }
}
