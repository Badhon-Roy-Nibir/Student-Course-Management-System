namespace EF55618Api.DTOS
{
    public class CourseSaveDTO
    {
        public int CourseCode { get; set; }

        public string CourseTitle { get; set; }

        public int TotalDurationHours { get; set; }

        public string CurrentEnrollmentStatus { get; set; }
    }
}
