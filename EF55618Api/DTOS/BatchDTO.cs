namespace EF55618Api.DTOS
{
    public class BatchDTO
    {
        public int BatchId { get; set; }

        public DateTime StartDate { get; set; }

        public decimal TuitionFee { get; set; }

        public string CurrentEnrollmentStatus { get; set; }
    }
}
