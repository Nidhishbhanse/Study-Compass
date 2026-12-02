using System;
namespace StudyCompass
{
    public abstract class AcademicTask
    {
        private int duration;

        public string Title { get; set; } = "";
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }

        // Prevents negative study duration.
        public int Duration
        {
            get 
            { 
                return duration; 
            }
            set
            {
                if (value >= 0)
                {
                    duration = value;
                }
            }
        }

        // Each TASK will calculate its own priority.
        public abstract int CalculatePriority();

        // Marks the task completed.
        public void MarkCompleted()
        {
            IsCompleted = true;
        }
    }
       
}
