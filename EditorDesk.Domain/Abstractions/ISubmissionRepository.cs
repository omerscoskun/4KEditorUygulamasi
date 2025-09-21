using EditorDesk.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditorDesk.Domain.Abstractions
{
    public interface ISubmissionRepository
    {
        Task<IReadOnlyList<Submission>> GetAllAsync(CancellationToken ct = default);
        Task AddAsync(Submission s, CancellationToken ct = default);
        Task UpdateAsync(Submission s, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
        Task<Submission?> GetByIdAsync(Guid id, CancellationToken ct = default);
    }
}
