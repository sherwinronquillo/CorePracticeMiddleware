using CorePracticeMiddleware.Models;
using CorePracticeMiddleware.Utils;
using System.Collections.Generic;

namespace CorePracticeMiddleware.Services
{
    public static class ValidationService
    {
        public static List<ValidationIssue> ValidatePatients(List<PatientCsv> patients)
        {
            var issues = new List<ValidationIssue>();
            for (int i = 0; i < patients.Count; i++)
            {
                var r = patients[i];
                if (string.IsNullOrWhiteSpace(r.FirstName)) issues.Add(new ValidationIssue { RowType = "Patient", RowIndex = i, Message = "Firstname required", Raw = ToLine(r) });
                if (string.IsNullOrWhiteSpace(r.LastName)) issues.Add(new ValidationIssue { RowType = "Patient", RowIndex = i, Message = "Lastname required", Raw = ToLine(r) });
                if (!string.IsNullOrWhiteSpace(r.Email) && !ValidationHelpers.IsValidEmail(r.Email)) issues.Add(new ValidationIssue { RowType = "Patient", RowIndex = i, Message = "Email invalid", Raw = ToLine(r) });
                if (!string.IsNullOrWhiteSpace(r.DOB) && !ValidationHelpers.TryParseDate(r.DOB, out _)) issues.Add(new ValidationIssue { RowType = "Patient", RowIndex = i, Message = "DOB invalid", Raw = ToLine(r) });
                if (!string.IsNullOrWhiteSpace(r.MobileNumber) && !ValidationHelpers.IsPhone(r.MobileNumber)) issues.Add(new ValidationIssue { RowType = "Patient", RowIndex = i, Message = "Mobile invalid", Raw = ToLine(r) });
            }
            return issues;
        }

        public static List<ValidationIssue> ValidateTreatments(List<TreatmentCsv> treatments)
        {
            var issues = new List<ValidationIssue>();
            for (int i = 0; i < treatments.Count; i++)
            {
                var r = treatments[i];
                if (string.IsNullOrWhiteSpace(r.Description)) issues.Add(new ValidationIssue { RowType = "Treatment", RowIndex = i, Message = "Description required", Raw = ToLine(r) });
                if (string.IsNullOrWhiteSpace(r.TreatmentItem)) issues.Add(new ValidationIssue { RowType = "Treatment", RowIndex = i, Message = "TreatmentItem required", Raw = ToLine(r) });
                if (string.IsNullOrWhiteSpace(r.Date) || !ValidationHelpers.TryParseDate(r.Date, out _)) issues.Add(new ValidationIssue { RowType = "Treatment", RowIndex = i, Message = "Date missing or invalid", Raw = ToLine(r) });
                if (string.IsNullOrWhiteSpace(r.Price) || !ValidationHelpers.TryParseDecimal(r.Price, out _)) issues.Add(new ValidationIssue { RowType = "Treatment", RowIndex = i, Message = "Price missing or invalid", Raw = ToLine(r) });
                if (string.IsNullOrWhiteSpace(r.PatientID)) issues.Add(new ValidationIssue { RowType = "Treatment", RowIndex = i, Message = "PatientID missing", Raw = ToLine(r) });
            }
            return issues;
        }

        private static string ToLine<T>(T obj)
        {
            var props = typeof(T).GetProperties();
            var vals = new List<string>();
            foreach (var p in props) vals.Add((p.GetValue(obj) ?? "").ToString());
            return string.Join(",", vals);
        }
    }
}
