using CsvHelper;
using CsvHelper.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace CorePracticeMiddleware.Services
{
    public static class CsvService
    {
        public static List<T> LoadCsv<T>(string path) where T : class
        {
            using var reader = new StreamReader(path);
            var cfg = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                MissingFieldFound = null,
                HeaderValidated = null,
                BadDataFound = null,
                TrimOptions = TrimOptions.Trim
            };
            using var csv = new CsvReader(reader, cfg);
            var records = csv.GetRecords<T>();
            return new List<T>(records);
        }
    }
}
