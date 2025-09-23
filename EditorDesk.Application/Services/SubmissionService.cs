using EditorDesk.Application.Dto;
using EditorDesk.Application.Interfaces;
using EditorDesk.Domain.Abstractions;
using EditorDesk.Domain.Entities;
using EditorDesk.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditorDesk.Application.Services
{
    public class SubmissionService(ISubmissionRepository repo) : ISubmissionService
    {
        public async Task<IReadOnlyList<SubmissionDto>> GetAllAsync()
            => (await repo.GetAllAsync()).Select(Map).ToList();

        public async Task<Guid> AddAsync(SubmissionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AuthorName)) throw new ArgumentException("Yazar adı zorunlu");
            if (string.IsNullOrWhiteSpace(dto.Title)) throw new ArgumentException("Başlık zorunlu");
            if (string.IsNullOrWhiteSpace(dto.AuthorEmail) && string.IsNullOrWhiteSpace(dto.Phone))
                throw new ArgumentException("E-posta veya telefon numarasından en az biri girilmelidir");
            var id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id;
            await repo.AddAsync(new Submission
            {
                Id = id,
                AuthorName = dto.AuthorName,
                AuthorEmail = dto.AuthorEmail,
                Phone = dto.Phone,
                Title = dto.Title,
                SubmittedAt = dto.SubmittedAt == default ? DateTime.Now : dto.SubmittedAt,
                Decision = dto.Decision,
                DecisionAt = dto.DecisionAt,
                AuthorNote = dto.AuthorNote,
                EditorNotes = dto.EditorNotes,
                FilePath = dto.FilePath,
                EditorName = dto.EditorName,
                Source = dto.Source
            });
            return id;
        }

        public Task UpdateAsync(SubmissionDto d)
            => repo.UpdateAsync(new Submission
            {
                Id = d.Id,
                AuthorName = d.AuthorName,
                AuthorEmail = d.AuthorEmail,
                Phone = d.Phone,
                Title = d.Title,
                SubmittedAt = d.SubmittedAt,
                Decision = d.Decision,
                DecisionAt = d.DecisionAt,
                AuthorNote = d.AuthorNote,
                EditorNotes = d.EditorNotes,
                FilePath = d.FilePath,
                EditorName = d.EditorName,
                Source = d.Source
            });

        public Task DeleteAsync(Guid id) => repo.DeleteAsync(id);

        public async Task SetDecisionAsync(Guid id, Decision decision, string? note, string? editorName = null)
        {
            var s = await repo.GetByIdAsync(id) ?? throw new InvalidOperationException("Kayıt bulunamadı");
            s.Decision = decision;
            s.DecisionAt = (decision == Decision.Bos) ? null : DateTime.Now;
            if (!string.IsNullOrWhiteSpace(editorName))
            {
                s.EditorName = editorName; // <-- Burası önemli!
                var editorTag = $"[Editör: {editorName}]";
                if (string.IsNullOrWhiteSpace(s.EditorNotes))
                    s.EditorNotes = editorTag;
                else if (!s.EditorNotes.Contains(editorTag))
                    s.EditorNotes = editorTag + "\n" + s.EditorNotes;
            }
            if (!string.IsNullOrWhiteSpace(note))
                s.EditorNotes = string.IsNullOrWhiteSpace(s.EditorNotes) ? note : $"{s.EditorNotes}\n{note}";
            await repo.UpdateAsync(s);
        }

        private static SubmissionDto Map(Submission s) =>
            new(s.Id, s.AuthorName, s.AuthorEmail, s.Phone, s.Title, s.SubmittedAt,
                s.Decision, s.DecisionAt, s.AuthorNote, s.EditorNotes, s.FilePath, s.EditorName, s.Source);

        private static string? GetEditorNameFromNotes(string? notes)
        {
            if (string.IsNullOrWhiteSpace(notes)) return null;
            var lines = notes.Split('\n');
            foreach (var line in lines)
            {
                if (line.StartsWith("[Editör:", StringComparison.OrdinalIgnoreCase))
                {
                    var end = line.IndexOf(']');
                    if (end > 0)
                        return line.Substring(8, end - 8).Trim();
                }
            }
            return null;
        }
    }
}
