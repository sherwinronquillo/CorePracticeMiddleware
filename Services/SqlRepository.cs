using CorePracticeMiddleware.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CorePracticeMiddleware.Services
{
    public class SqlRepository
    {
        private readonly string _connectionString;
        public SqlRepository(string connectionString) => _connectionString = connectionString;

        private SqlConnection GetConn() => new SqlConnection(_connectionString);

        public int InsertPatient(SqlConnection conn, SqlTransaction tx, Patient p)
        {
            var sql = @"
            INSERT INTO dbo.tblPatient (PatientIdentifier, PatientNo, Firstname, Lastname, Middlename, PreferredName, DateOfBirth, Title, Sex,
                Email, HomePhone, Mobile, Occupation, CompanyName, AddressLine1, AddressLine2, Suburb, Postcode, State, Country, IsDeleted)
            OUTPUT INSERTED.PatientId
            VALUES (@PatientIdentifier, @PatientNo, @Firstname, @Lastname, @Middlename, @PreferredName, @DateOfBirth, @Title, @Sex,
                @Email, @HomePhone, @Mobile, @Occupation, @CompanyName, @AddressLine1, @AddressLine2, @Suburb, @Postcode, @State, @Country, @IsDeleted);";

            return conn.ExecuteScalar<int>(sql, p, tx);
        }

        public int InsertTreatment(SqlConnection conn, SqlTransaction tx, Treatment t)
        {
            var sql = @"
            INSERT INTO dbo.tblTreatment (TreatmentIdentifier, CompleteDate, Description, ItemCode, Tooth, Surface, Quantity, Fee, InvoiceId, PatientId, IsPaid, IsVoided)
            OUTPUT INSERTED.TreatmentId
            VALUES (@TreatmentIdentifier, @CompleteDate, @Description, @ItemCode, @Tooth, @Surface, @Quantity, @Fee, @InvoiceId, @PatientId, @IsPaid, @IsVoided);";
            return conn.ExecuteScalar<int>(sql, t, tx);
        }

        public int GetNextInvoiceNo(SqlConnection conn, SqlTransaction tx)
        {
            return conn.ExecuteScalar<int>("SELECT NEXT VALUE FOR dbo.InvoiceSequence;", transaction: tx);
        }

        public int InsertInvoice(SqlConnection conn, SqlTransaction tx, Invoice invoice)
        {
            var sql = @"
            INSERT INTO dbo.tblInvoice (InvoiceIdentifier, InvoiceNo, InvoiceDate, DueDate, Note, Total, Paid, Discount, PatientId, IsDeleted)
            OUTPUT INSERTED.InvoiceId
            VALUES (@InvoiceIdentifier, @InvoiceNo, @InvoiceDate, @DueDate, @Note, @Total, @Paid, @Discount, @PatientId, @IsDeleted);";

            return conn.ExecuteScalar<int>(sql, invoice, tx);
        }

        public int InsertInvoiceLine(SqlConnection conn, SqlTransaction tx, InvoiceLineItem li)
        {
            var sql = @"
            INSERT INTO dbo.tblInvoiceLineItem (InvoiceLineItemIdentifier, Description, ItemCode, Quantity, UnitAmount, LineAmount, PatientId, TreatmentId, InvoiceId)
            OUTPUT INSERTED.InvoiceLineItemId
            VALUES (@InvoiceLineItemIdentifier, @Description, @ItemCode, @Quantity, @UnitAmount, @LineAmount, @PatientId, @TreatmentId, @InvoiceId);";

            return conn.ExecuteScalar<int>(sql, li, tx);
        }

        public void UpdateTreatmentInvoiceId(SqlConnection conn, SqlTransaction tx, int treatmentId, int invoiceId)
        {
            conn.Execute("UPDATE dbo.tblTreatment SET InvoiceId = @InvoiceId WHERE TreatmentId = @TreatmentId",
                new { InvoiceId = invoiceId, TreatmentId = treatmentId }, tx);
        }
    }
}
