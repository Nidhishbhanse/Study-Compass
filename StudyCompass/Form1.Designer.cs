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
            components = new System.ComponentModel.Container();
            lblHeading = new Label();
            lblMyTasks = new Label();
            listTasks = new ListBox();
            btnAddTask = new Button();
            btnMarkCompleted = new Button();
            btnRecommend = new Button();
            lblProgress = new Label();
            lblRecommendation = new Label();
            lblTaskTitle = new Label();
            Title_txtbox = new TextBox();
            lblTaskType = new Label();
            TaskType_CB = new ComboBox();
            labelDueDate = new Label();
            dtp_DueDate = new DateTimePicker();
            label_Duration = new Label();
            numeric_UpDownDue = new NumericUpDown();
            label_Difficulty = new Label();
            Difficulty_UpDown = new NumericUpDown();
            label_Topic = new Label();
            Topic_TextBox = new TextBox();
            Progress_Bar = new ProgressBar();
            label_FocusTimer = new Label();
            label_Timer = new Label();
            button_Start = new Button();
            button2 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)numeric_UpDownDue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Difficulty_UpDown).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Yu Gothic", 23F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.FromArgb(236, 240, 241);
            lblHeading.Location = new Point(20, 23);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(434, 59);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "STUDY COMPASS";
            lblHeading.Click += lblHeading_Click;
            // 
            // lblMyTasks
            // 
            lblMyTasks.AutoSize = true;
            lblMyTasks.Font = new Font("Yu Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMyTasks.ForeColor = Color.FromArgb(245, 246, 250);
            lblMyTasks.Location = new Point(224, 100);
            lblMyTasks.Name = "lblMyTasks";
            lblMyTasks.Size = new Size(196, 42);
            lblMyTasks.TabIndex = 1;
            lblMyTasks.Text = "MY TASKS:";
            lblMyTasks.Click += lblMyTasks_Click;
            // 
            // listTasks
            // 
            listTasks.BackColor = Color.Black;
            listTasks.Font = new Font("Yu Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listTasks.ForeColor = Color.FromArgb(234, 32, 39);
            listTasks.FormattingEnabled = true;
            listTasks.IntegralHeight = false;
            listTasks.Location = new Point(224, 148);
            listTasks.Name = "listTasks";
            listTasks.Size = new Size(480, 230);
            listTasks.TabIndex = 2;
            listTasks.SelectedIndexChanged += listTasks_SelectedIndexChanged;
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.Black;
            btnAddTask.FlatStyle = FlatStyle.Flat;
            btnAddTask.Font = new Font("Yu Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTask.ForeColor = Color.FromArgb(245, 246, 250);
            btnAddTask.Location = new Point(224, 386);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(234, 45);
            btnAddTask.TabIndex = 3;
            btnAddTask.Text = "ADD TASK";
            btnAddTask.UseVisualStyleBackColor = false;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // btnMarkCompleted
            // 
            btnMarkCompleted.BackColor = Color.Black;
            btnMarkCompleted.FlatStyle = FlatStyle.Flat;
            btnMarkCompleted.Font = new Font("Yu Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMarkCompleted.ForeColor = Color.FromArgb(76, 209, 55);
            btnMarkCompleted.Location = new Point(464, 386);
            btnMarkCompleted.Name = "btnMarkCompleted";
            btnMarkCompleted.Size = new Size(240, 45);
            btnMarkCompleted.TabIndex = 4;
            btnMarkCompleted.Text = "MARK COMPLETED";
            btnMarkCompleted.UseVisualStyleBackColor = false;
            btnMarkCompleted.Click += btnMarkCompleted_Click;
            // 
            // btnRecommend
            // 
            btnRecommend.BackColor = Color.Black;
            btnRecommend.FlatStyle = FlatStyle.Flat;
            btnRecommend.Font = new Font("Yu Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecommend.ForeColor = Color.White;
            btnRecommend.Location = new Point(224, 443);
            btnRecommend.Name = "btnRecommend";
            btnRecommend.Size = new Size(480, 39);
            btnRecommend.TabIndex = 5;
            btnRecommend.Text = "RECOMMEND NEXT TASK";
            btnRecommend.UseVisualStyleBackColor = false;
            btnRecommend.Click += btnRecommend_Click;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProgress.ForeColor = Color.FromArgb(76, 209, 55);
            lblProgress.Location = new Point(722, 160);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(243, 31);
            lblProgress.TabIndex = 6;
            lblProgress.Text = "Completed Tasks: 0";
            lblProgress.Click += lblProgress_Click;
            // 
            // lblRecommendation
            // 
            lblRecommendation.AutoSize = true;
            lblRecommendation.Font = new Font("Yu Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecommendation.ForeColor = Color.FromArgb(234, 32, 39);
            lblRecommendation.Location = new Point(724, 231);
            lblRecommendation.Name = "lblRecommendation";
            lblRecommendation.Size = new Size(189, 29);
            lblRecommendation.TabIndex = 7;
            lblRecommendation.Text = "Next Task: None";
            lblRecommendation.Click += lblRecommendation_Click;
            // 
            // lblTaskTitle
            // 
            lblTaskTitle.AutoSize = true;
            lblTaskTitle.Font = new Font("Yu Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaskTitle.ForeColor = Color.FromArgb(245, 246, 250);
            lblTaskTitle.Location = new Point(21, 100);
            lblTaskTitle.Name = "lblTaskTitle";
            lblTaskTitle.Size = new Size(108, 26);
            lblTaskTitle.TabIndex = 8;
            lblTaskTitle.Text = "Task Title";
            lblTaskTitle.Click += lblTaskTitle_Click;
            // 
            // Title_txtbox
            // 
            Title_txtbox.Location = new Point(20, 131);
            Title_txtbox.Name = "Title_txtbox";
            Title_txtbox.Size = new Size(180, 34);
            Title_txtbox.TabIndex = 9;
            // 
            // lblTaskType
            // 
            lblTaskType.AutoSize = true;
            lblTaskType.Font = new Font("Yu Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaskType.ForeColor = Color.FromArgb(245, 246, 250);
            lblTaskType.Location = new Point(21, 181);
            lblTaskType.Name = "lblTaskType";
            lblTaskType.Size = new Size(109, 26);
            lblTaskType.TabIndex = 10;
            lblTaskType.Text = "Task Type";
            // 
            // TaskType_CB
            // 
            TaskType_CB.DropDownStyle = ComboBoxStyle.DropDownList;
            TaskType_CB.Font = new Font("Microsoft Sans Serif", 8.25F);
            TaskType_CB.ForeColor = Color.FromArgb(0, 0, 0, 4);
            TaskType_CB.FormattingEnabled = true;
            TaskType_CB.Items.AddRange(new object[] { "Assignments", "Study Task" });
            TaskType_CB.Location = new Point(23, 212);
            TaskType_CB.Name = "TaskType_CB";
            TaskType_CB.Size = new Size(182, 28);
            TaskType_CB.TabIndex = 11;
            // 
            // labelDueDate
            // 
            labelDueDate.AutoSize = true;
            labelDueDate.Font = new Font("Yu Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDueDate.ForeColor = Color.FromArgb(245, 246, 250);
            labelDueDate.Location = new Point(20, 255);
            labelDueDate.Name = "labelDueDate";
            labelDueDate.Size = new Size(104, 26);
            labelDueDate.TabIndex = 12;
            labelDueDate.Text = "Due Date";
            // 
            // dtp_DueDate
            // 
            dtp_DueDate.Format = DateTimePickerFormat.Short;
            dtp_DueDate.Location = new Point(23, 286);
            dtp_DueDate.Name = "dtp_DueDate";
            dtp_DueDate.Size = new Size(181, 34);
            dtp_DueDate.TabIndex = 13;
            // 
            // label_Duration
            // 
            label_Duration.AutoSize = true;
            label_Duration.Font = new Font("Yu Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_Duration.ForeColor = Color.FromArgb(245, 246, 250);
            label_Duration.Location = new Point(20, 340);
            label_Duration.Name = "label_Duration";
            label_Duration.Size = new Size(198, 26);
            label_Duration.TabIndex = 14;
            label_Duration.Text = "Duration (minutes)";
            label_Duration.Click += label1_Click;
            // 
            // numeric_UpDownDue
            // 
            numeric_UpDownDue.Location = new Point(23, 371);
            numeric_UpDownDue.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            numeric_UpDownDue.Name = "numeric_UpDownDue";
            numeric_UpDownDue.Size = new Size(180, 34);
            numeric_UpDownDue.TabIndex = 15;
            numeric_UpDownDue.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // label_Difficulty
            // 
            label_Difficulty.AutoSize = true;
            label_Difficulty.Font = new Font("Yu Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_Difficulty.ForeColor = Color.FromArgb(245, 246, 250);
            label_Difficulty.Location = new Point(21, 417);
            label_Difficulty.Name = "label_Difficulty";
            label_Difficulty.Size = new Size(138, 26);
            label_Difficulty.TabIndex = 16;
            label_Difficulty.Text = "Difficulty 1-5";
            label_Difficulty.Click += label1_Click_1;
            // 
            // Difficulty_UpDown
            // 
            Difficulty_UpDown.Location = new Point(23, 448);
            Difficulty_UpDown.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            Difficulty_UpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            Difficulty_UpDown.Name = "Difficulty_UpDown";
            Difficulty_UpDown.Size = new Size(180, 34);
            Difficulty_UpDown.TabIndex = 17;
            Difficulty_UpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label_Topic
            // 
            label_Topic.AutoSize = true;
            label_Topic.Font = new Font("Yu Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_Topic.ForeColor = Color.FromArgb(245, 246, 250);
            label_Topic.Location = new Point(23, 497);
            label_Topic.Name = "label_Topic";
            label_Topic.Size = new Size(64, 26);
            label_Topic.TabIndex = 18;
            label_Topic.Text = "Topic";
            // 
            // Topic_TextBox
            // 
            Topic_TextBox.Font = new Font("Microsoft Sans Serif", 8.25F);
            Topic_TextBox.Location = new Point(23, 528);
            Topic_TextBox.Name = "Topic_TextBox";
            Topic_TextBox.Size = new Size(181, 26);
            Topic_TextBox.TabIndex = 19;
            // 
            // Progress_Bar
            // 
            Progress_Bar.ForeColor = Color.FromArgb(76, 209, 55);
            Progress_Bar.Location = new Point(722, 194);
            Progress_Bar.Name = "Progress_Bar";
            Progress_Bar.Size = new Size(301, 13);
            Progress_Bar.TabIndex = 20;
            Progress_Bar.Click += Progress_Bar_Click;
            // 
            // label_FocusTimer
            // 
            label_FocusTimer.AutoSize = true;
            label_FocusTimer.Font = new Font("Yu Gothic", 18F, FontStyle.Bold);
            label_FocusTimer.ForeColor = Color.FromArgb(236, 240, 241);
            label_FocusTimer.Location = new Point(746, 319);
            label_FocusTimer.Name = "label_FocusTimer";
            label_FocusTimer.Size = new Size(277, 47);
            label_FocusTimer.TabIndex = 21;
            label_FocusTimer.Text = "FOCUS TIMER";
            label_FocusTimer.Click += label_FocusTimer_Click;
            // 
            // label_Timer
            // 
            label_Timer.AutoSize = true;
            label_Timer.Font = new Font("Yu Gothic", 22F, FontStyle.Bold);
            label_Timer.ForeColor = Color.FromArgb(231, 76, 60);
            label_Timer.Location = new Point(806, 373);
            label_Timer.Name = "label_Timer";
            label_Timer.Size = new Size(137, 56);
            label_Timer.TabIndex = 22;
            label_Timer.Text = "25:00";
            label_Timer.Click += label2_Click;
            // 
            // button_Start
            // 
            button_Start.BackColor = Color.FromArgb(45, 52, 54);
            button_Start.Font = new Font("Yu Gothic", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_Start.ForeColor = Color.FromArgb(52, 152, 219);
            button_Start.Location = new Point(746, 443);
            button_Start.Name = "button_Start";
            button_Start.Size = new Size(112, 56);
            button_Start.TabIndex = 23;
            button_Start.Text = "START";
            button_Start.UseVisualStyleBackColor = false;
            button_Start.Click += button_Start_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(45, 52, 54);
            button2.Font = new Font("Yu Gothic", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.FromArgb(232, 65, 24);
            button2.Location = new Point(902, 443);
            button2.Name = "button2";
            button2.Size = new Size(112, 56);
            button2.TabIndex = 24;
            button2.Text = "RESET";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1073, 624);
            Controls.Add(button2);
            Controls.Add(button_Start);
            Controls.Add(label_Timer);
            Controls.Add(label_FocusTimer);
            Controls.Add(Progress_Bar);
            Controls.Add(Topic_TextBox);
            Controls.Add(label_Topic);
            Controls.Add(Difficulty_UpDown);
            Controls.Add(label_Difficulty);
            Controls.Add(numeric_UpDownDue);
            Controls.Add(label_Duration);
            Controls.Add(dtp_DueDate);
            Controls.Add(labelDueDate);
            Controls.Add(TaskType_CB);
            Controls.Add(lblTaskType);
            Controls.Add(Title_txtbox);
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
            ForeColor = Color.Coral;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudyCompass";
            ((System.ComponentModel.ISupportInitialize)numeric_UpDownDue).EndInit();
            ((System.ComponentModel.ISupportInitialize)Difficulty_UpDown).EndInit();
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
        private TextBox Title_txtbox;
        private Label lblTaskType;
        private ComboBox TaskType_CB;
        private Label labelDueDate;
        private DateTimePicker dtp_DueDate;
        private Label label_Duration;
        private NumericUpDown numeric_UpDownDue;
        private Label label_Difficulty;
        private NumericUpDown Difficulty_UpDown;
        private Label label_Topic;
        private TextBox Topic_TextBox;
        private ProgressBar Progress_Bar;
        private Label label_FocusTimer;
        private Label label_Timer;
        private Button button_Start;
        private Button button2;
        private System.Windows.Forms.Timer timer1;
    }
}
