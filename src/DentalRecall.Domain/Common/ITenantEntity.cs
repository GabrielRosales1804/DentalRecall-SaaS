using System;
using System.Collections.Generic;
using System.Text;

namespace DentalRecall.Domain.Common
{
    public interface ITenantEntity
    {
        Guid TenantId { get; set; }
    }
}
