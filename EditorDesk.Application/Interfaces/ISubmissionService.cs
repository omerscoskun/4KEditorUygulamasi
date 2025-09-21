using EditorDesk.Application.Dto;
using EditorDesk.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditorDesk.Application.Interfaces
{
    public interface ISubmissionService
    {
        Task<IReadOnlyList<SubmissionDto>> GetAllAsync();
        Task<Guid> AddAsync(SubmissionDto dto);
        Task UpdateAsync(SubmissionDto dto);
        Task DeleteAsync(Guid id);
        Task SetDecisionAsync(Guid id, Decision decision, string? note, string? editorName = null);
    }
}
