using System;

namespace CorePracticeMiddleware.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string PatientIdentifier { get; set; }
        public string PatientNo { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Middlename { get; set; }
        public string PreferredName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Title { get; set; }
        public string Sex { get; set; }
        public string Email { get; set; }
        public string HomePhone { get; set; }
        public string Mobile { get; set; }
        public string Occupation { get; set; }
        public string CompanyName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string Suburb { get; set; }
        public string Postcode { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class Treatment
    {
        public int TreatmentId { get; set; }
        public string TreatmentIdentifier { get; set; }
        public DateTime? CompleteDate { get; set; }
        public string Description { get; set; }
        public string ItemCode { get; set; }
        public string Tooth { get; set; }
        public string Surface { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal Fee { get; set; }
        public int? InvoiceId { get; set; }
        public int PatientId { get; set; }
        public bool IsPaid { get; set; }
        public bool IsVoided { get; set; }
    }

    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string InvoiceIdentifier { get; set; }
        public int InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Note { get; set; }
        public decimal Total { get; set; }
        public decimal Paid { get; set; }
        public decimal Discount { get; set; }
        public int PatientId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class InvoiceLineItem
    {
        public int InvoiceLineItemId { get; set; }
        public string InvoiceLineItemIdentifier { get; set; }
        public string Description { get; set; }
        public string ItemCode { get; set; }
        public int Quantity { get; set; }
        public decimal UnitAmount { get; set; }
        public decimal LineAmount { get; set; }
        public int PatientId { get; set; }
        public int TreatmentId { get; set; }
        public int InvoiceId { get; set; }
    }

    public class ValidationIssue
    {
        public string RowType { get; set; }
        public int RowIndex { get; set; }
        public string Message { get; set; }
        public string Raw { get; set; }
    }
}