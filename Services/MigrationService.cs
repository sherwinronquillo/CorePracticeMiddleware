using CorePracticeMiddleware.Models;
using CorePracticeMiddleware.Utils;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CorePracticeMiddleware.Services
{
    public class MigrationService
    {
        private readonly SqlRepository _repo;
        private readonly string _connectionString;
        public MigrationService(string connectionString)
        {
            _connectionString = connectionString;
            _repo = new SqlRepository(connectionString);
        }

        public MigrationSummary Migrate(List<PatientCsv> patientsCsv, List<TreatmentCsv> treatmentsCsv, out List<ValidationIssue> issues)
        {
            issues = new List<ValidationIssue>();
            var pIssues = ValidationService.ValidatePatients(patientsCsv);
            var tIssues = ValidationService.ValidateTreatments(treatmentsCsv);
            issues.AddRange(pIssues); issues.AddRange(tIssues);

            var summary = new MigrationSummary();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                // Insert patients
                var csvPatientMap = new Dictionary<string, int>();
                foreach (var pCsv in patientsCsv)
                {
                    var p = new Patient
                    {
                        PatientIdentifier = Guid.NewGuid().ToString(),
                        PatientNo = pCsv.Id,
                        Firstname = (pCsv.FirstName ?? "").Trim(),
                        Lastname = (pCsv.LastName ?? "").Trim(),
                        DateOfBirth = ValidationHelpers.TryParseDate(pCsv.DOB, out var dt) ? dt : (DateTime?)null,
                        Sex = pCsv.Gender,
                        Email = pCsv.Email,
                        HomePhone = pCsv.PhoneNumber,
                        Mobile = pCsv.MobileNumber,
                        AddressLine1 = "250 Collins St",
                        Suburb = pCsv.Suburb,
                        Postcode = pCsv.Postcode,
                        State = pCsv.State,
                        IsDeleted = false
                    };

                    var newPatientId = _repo.InsertPatient(conn, tx, p);
                    csvPatientMap[pCsv.Id] = newPatientId;
                    summary.PatientsInserted++;
                }

                // Insert treatments
                var csvTreatmentMap = new Dictionary<string, int>();
                foreach (var tCsv in treatmentsCsv)
                {
                    var t = new Treatment
                    {
                        TreatmentIdentifier = tCsv.Id,
                        CompleteDate = ValidationHelpers.TryParseDate(tCsv.Date, out var dt) ? dt : (DateTime?)null,
                        Description = tCsv.Description,
                        ItemCode = tCsv.TreatmentItem,
                        Tooth = tCsv.ToothNumber,
                        Surface = tCsv.Surface,
                        Quantity = 1,
                        Fee = ValidationHelpers.TryParseDecimal(tCsv.Price, out var dec) ? dec : 0m,
                        PatientId = csvPatientMap.ContainsKey(tCsv.PatientID) ? csvPatientMap[tCsv.PatientID] : 0,
                        IsPaid = ValidationHelpers.ParseBoolOrNumericPaidIndicator(tCsv.Paid, out var paidNumeric) ? (paidNumeric > 0m) : false,
                        IsVoided = false
                    };

                    var newTid = _repo.InsertTreatment(conn, tx, t);
                    csvTreatmentMap[tCsv.Id] = newTid;
                    summary.TreatmentsInserted++;
                }

                // Group treatments by patient + date -> invoices
                var groups = treatmentsCsv
                    .Where(t => !string.IsNullOrWhiteSpace(t.PatientID))
                    .GroupBy(t =>
                    {
                        var d = ValidationHelpers.TryParseDate(t.Date, out var dd) ? dd.Date : DateTime.MinValue;
                        return new { t.PatientID, Date = d };
                    })
                    .Where(g => g.Key.Date != DateTime.MinValue);

                foreach (var g in groups)
                {
                    if (!csvPatientMap.TryGetValue(g.Key.PatientID, out var dbPatientId))
                        continue;

                    decimal total = 0m, paid = 0m;
                    var lines = new List<InvoiceLineItem>();

                    foreach (var tCsv in g)
                    {
                        var qty = 1;
                        var unit = ValidationHelpers.TryParseDecimal(tCsv.Price, out var u) ? u : 0m;
                        var lineAmt = unit * qty;
                        total += lineAmt;

                        if (ValidationHelpers.TryParseDecimal(tCsv.Paid, out var paidNum)) paid += paidNum;
                        else if (ValidationHelpers.ParseBool(tCsv.Paid)) paid += lineAmt;

                        var tDbId = csvTreatmentMap.ContainsKey(tCsv.Id) ? csvTreatmentMap[tCsv.Id] : 0;
                        lines.Add(new InvoiceLineItem
                        {
                            InvoiceLineItemIdentifier = Guid.NewGuid().ToString(),
                            Description = tCsv.Description,
                            ItemCode = tCsv.TreatmentItem,
                            Quantity = qty,
                            UnitAmount = unit,
                            LineAmount = lineAmt,
                            PatientId = dbPatientId,
                            TreatmentId = tDbId
                        });
                    }

                    var inv = new Invoice
                    {
                        InvoiceIdentifier = Guid.NewGuid().ToString(),
                        InvoiceNo = _repo.GetNextInvoiceNo(conn, tx),
                        InvoiceDate = g.Key.Date,
                        DueDate = g.Key.Date.AddDays(30),
                        Total = total,
                        Paid = paid,
                        Discount = 0m,
                        PatientId = dbPatientId,
                        IsDeleted = false
                    };

                    var invId = _repo.InsertInvoice(conn, tx, inv);
                    summary.InvoicesInserted++;

                    foreach (var li in lines)
                    {
                        li.InvoiceId = invId;
                        _repo.InsertInvoiceLine(conn, tx, li);
                        summary.InvoiceLinesInserted++;

                        if (li.TreatmentId > 0)
                            _repo.UpdateTreatmentInvoiceId(conn, tx, li.TreatmentId, invId);
                    }
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }

            return summary;
        }
    }

    public class MigrationSummary
    {
        public int PatientsInserted { get; set; } = 0;
        public int TreatmentsInserted { get; set; } = 0;
        public int InvoicesInserted { get; set; } = 0;
        public int InvoiceLinesInserted { get; set; } = 0;
    }
}
