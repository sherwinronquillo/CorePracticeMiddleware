namespace CorePracticeMiddleware.Models
{
    public class PatientCsv
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNumber { get; set; }
        public string Suburb { get; set; }
        public string Postcode { get; set; }
        public string State { get; set; }
    }

    public class TreatmentCsv
    {
        public string Id { get; set; }
        public string Date { get; set; }
        public string Description { get; set; }
        public string TreatmentItem { get; set; }
        public string ToothNumber { get; set; }
        public string Surface { get; set; }
        public string Price { get; set; }
        public string PatientID { get; set; }
        public string Paid { get; set; }
    }
}