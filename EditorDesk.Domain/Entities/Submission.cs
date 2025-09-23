using EditorDesk.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditorDesk.Domain.Entities
{
    public class Submission
    {
        public Guid Id { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public Decision Decision { get; set; } = Decision.Bos;
        public string? EditorName { get; set; }
        public DateTime? DecisionAt { get; set; }
        public string? AuthorNote { get; set; }
        public string? EditorNotes { get; set; }
        public string? FilePath { get; set; }
        public string Phone { get; set; } = string.Empty;
        public SourceType Source { get; set; } = SourceType.Belirtilmemis;
    }

}
