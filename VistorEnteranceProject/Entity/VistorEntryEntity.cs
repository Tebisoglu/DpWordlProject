using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class VisitorEntryEntity
    {
        public Guid Id { get; set; }
        public string EntranceId { get; set; } = string.Empty;
        public string VisitorName { get; set; } = string.Empty;
        public string VisitorEmail { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string TeamCode { get; set; } = string.Empty;
        public bool AcceptedRules { get; set; }
        public DateTime CheckInTimeUtc { get; set; }
    }
}
