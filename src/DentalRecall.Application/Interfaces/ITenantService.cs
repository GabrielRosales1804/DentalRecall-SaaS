using System;
using System.Collections.Generic;
using System.Text;

namespace DentalRecall.Application.Interfaces
{
    public interface ITenantService
    {
        Guid GetTenantId();
    }
}
