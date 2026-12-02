using System;
namespace StudyCompass
{
    public class Assignment : AcademicTask
    {
        public int Difficulty { get; set; }

        // This Calculates the priority of an assignment
        public override int CalculatePriority()
        {
            return Difficulty * 2;
        }
    }
}