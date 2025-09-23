using EditorDesk.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditorDesk.Application.Dto
{
    public record SubmissionDto(
        Guid Id,
        string AuthorName,
        string AuthorEmail,
        string Phone, // yeni eklendi
        string Title,
        DateTime SubmittedAt,
        Decision Decision,
        DateTime? DecisionAt,
        string? AuthorNote, // Yazar notu
        string? EditorNotes, // Editör notları
        string? FilePath,
        string? EditorName = null,
        SourceType Source = SourceType.Belirtilmemis
    );
}
