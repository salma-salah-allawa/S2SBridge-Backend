using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.Interfaces
{
    public interface IDataSeeder
    {
        Task SeedAsync(CancellationToken cancellationToken = default);
    }
}
