using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
