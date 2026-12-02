using System;
using System.Collections.Generic;

namespace StudyCompass
{
    public class StudyPlanner
    {
        private List<AcademicTask> tasks = new List<AcademicTask>();

        //Adds a task to planner 
        public void AddTask(AcademicTask task)
        {
            tasks.Add(task);
        }

        //Recommends the incomplete task with the highest priority
        public AcademicTask? RecommendNextTask()
        {
            AcademicTask? nextTask = null;

            foreach (AcademicTask task in tasks)
            {
                if (!task.IsCompleted)
                {
                    if(nextTask == null || task.CalculatePriority() > nextTask.CalculatePriority())
                    {
                        nextTask = task;
                    }
                }
            }

            return nextTask;
        }

        // counts the number of completed tasks
        public int GetCompletedCount()
        {
            int count = 0;

            foreach(AcademicTask task in tasks)
            {
                if (task.IsCompleted)
                {
                    count++;
                }
            }
            return count;
        }

        
    }
}
