using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Pin.Report
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.Pin.Report;

    public interface IReportRepository : IRepositoryBase<Report>
    {
        Task<IReadOnlyList<Report>> GetPendingAsync(
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Report>> GetByReporterIdAsync(
            Guid reporterId,
            CancellationToken cancellationToken = default);
    }
}
