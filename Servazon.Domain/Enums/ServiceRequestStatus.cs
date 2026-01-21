using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Enums
{
    public enum ServiceRequestStatus
    {
        Requested = 1,
        Searching = 2,
        Assigned = 3,
        OnTheWay = 4,
        Arrived = 5,
        InProgress = 6,
        Completed = 7,
        Cancelled = 8
    }
}
