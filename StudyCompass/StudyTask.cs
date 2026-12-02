using System;
namespace StudyCompass
{
    public class StudyTask : AcademicTask
    {
        public string Topic { get; set; } = "";

        // This calculate the priority of Study task
        public override int CalculatePriority()
        {
            return Duration / 30;
        }
    }
}
