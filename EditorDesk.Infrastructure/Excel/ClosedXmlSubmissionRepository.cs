using ClosedXML.Excel;
using EditorDesk.Domain.Abstractions;
using EditorDesk.Domain.Entities;
using EditorDesk.Domain.Enum;
using EditorDesk.Infrastructure.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditorDesk.Infrastructure.Excel
{
    public class ClosedXmlSubmissionRepository(LocalSettingsManager settings) : ISubmissionRepository
    {
        private const string Sheet = "Submissions";
        private static readonly string[] Headers = [
            "Id", "Yazar Adı", "Yazar Email", "Telefon", "Kaynak", "Eser", "Başvurulan Tarih", "Karar",
            "Kararı Veren Editör", "Karar Tarihi", "Yazar Notu", "Editör Notları", "Dosya Yolu"
        ];

        private XLWorkbook OpenOrCreate()
        {
            var path = settings.ExcelPath;
            if (File.Exists(path)) return new XLWorkbook(path);

            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add(Sheet);
            for (int i = 0; i < Headers.Length; i++) ws.Cell(1, i + 1).Value = Headers[i];
            wb.SaveAs(path);
            return wb;
        }

        private static int FindRowById(IXLWorksheet ws, Guid id)
        {
            var last = ws.LastRowUsed()?.RowNumber() ?? 1;
            for (int r = 2; r <= last; r++)
                if (Guid.TryParse(ws.Cell(r, 1).GetString(), out var gid) && gid == id) return r;
            return -1;
        }

        // Okuma
        public async Task<IReadOnlyList<Submission>> GetAllAsync(CancellationToken _ = default)
        {
            using var wb = OpenOrCreate();
            var ws = wb.Worksheet(Sheet);
            var last = ws.LastRowUsed()?.RowNumber() ?? 1;
            var list = new List<Submission>();
            for (int r = 2; r <= last; r++)
            {
                var s = new Submission
                {
                    Id = Guid.Parse(ws.Cell(r, 1).GetString()),
                    AuthorName = ws.Cell(r, 2).GetString(),
                    AuthorEmail = ws.Cell(r, 3).GetString(),
                    Phone = ws.Cell(r, 4).GetString(),
                    Source = Enum.TryParse(ws.Cell(r, 5).GetString(), out SourceType k) ? k : SourceType.Belirtilmemis,
                    Title = ws.Cell(r, 6).GetString(),
                    SubmittedAt = ws.Cell(r, 7).GetDateTime(),
                    Decision = Enum.TryParse(ws.Cell(r, 8).GetString(), out Decision d) ? d : Decision.Bos,
                    EditorName = ws.Cell(r, 9).GetString(),
                    DecisionAt = ws.Cell(r, 10).IsEmpty() ? null : ws.Cell(r, 10).GetDateTime(),
                    AuthorNote = ws.Cell(r, 11).GetString(),
                    EditorNotes = ws.Cell(r, 12).GetString(),
                    FilePath = ws.Cell(r, 13).GetString(),
                };
                list.Add(s);
            }
            return await Task.FromResult(list);
        }

        // Yazma (AddAsync ve UpdateAsync)
        public async Task AddAsync(Submission s, CancellationToken _ = default)
        {
            if (s.Id == Guid.Empty) s.Id = Guid.NewGuid();
            using var wb = OpenOrCreate();
            var ws = wb.Worksheet(Sheet);
            var next = (ws.LastRowUsed()?.RowNumber() ?? 1) + 1;

            ws.Cell(next, 1).Value = s.Id.ToString();
            ws.Cell(next, 2).Value = s.AuthorName;
            ws.Cell(next, 3).Value = s.AuthorEmail;
            ws.Cell(next, 4).Value = s.Phone;
            ws.Cell(next, 5).Value = s.Source.ToString();
            ws.Cell(next, 6).Value = s.Title;
            ws.Cell(next, 7).Value = s.SubmittedAt;
            ws.Cell(next, 8).Value = s.Decision.ToString();
            ws.Cell(next, 9).Value = s.EditorName;
            ws.Cell(next, 10).Value = s.DecisionAt;
            ws.Cell(next, 11).Value = s.AuthorNote;
            ws.Cell(next, 12).Value = s.EditorNotes;
            ws.Cell(next, 13).Value = s.FilePath;

            wb.SaveAs(settings.ExcelPath);
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(Submission s, CancellationToken _ = default)
        {
            using var wb = OpenOrCreate();
            var ws = wb.Worksheet(Sheet);
            var row = FindRowById(ws, s.Id);
            if (row < 0) throw new InvalidOperationException("Kayıt yok");

            ws.Cell(row, 2).Value = s.AuthorName;
            ws.Cell(row, 3).Value = s.AuthorEmail;
            ws.Cell(row, 4).Value = s.Phone;
            ws.Cell(row, 5).Value = s.Source.ToString();
            ws.Cell(row, 6).Value = s.Title;
            ws.Cell(row, 7).Value = s.SubmittedAt;
            ws.Cell(row, 8).Value = s.Decision.ToString();
            ws.Cell(row, 9).Value = s.EditorName;
            ws.Cell(row, 10).Value = s.DecisionAt;
            ws.Cell(row, 11).Value = s.AuthorNote;
            ws.Cell(row, 12).Value = s.EditorNotes;
            ws.Cell(row, 13).Value = s.FilePath;

            wb.SaveAs(settings.ExcelPath);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Guid id, CancellationToken _ = default)
        {
            using var wb = OpenOrCreate();
            var ws = wb.Worksheet(Sheet);
            var row = FindRowById(ws, id);
            if (row > 0) ws.Row(row).Delete();
            wb.SaveAs(settings.ExcelPath);
            await Task.CompletedTask;
        }

        public async Task<Submission?> GetByIdAsync(Guid id, CancellationToken _ = default)
        {
            using var wb = OpenOrCreate();
            var ws = wb.Worksheet(Sheet);
            var row = FindRowById(ws, id);
            if (row < 0) return null;
            var list = await GetAllAsync();
            return list.FirstOrDefault(x => x.Id == id);
        }
    }
}
