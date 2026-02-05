using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class SystemSetting : BaseEntity
    {

        public string Key { get; set; } = null!;   // ShiftRevenueAccountId
        public string Value { get; set; } = null!; // 16
        public string? Description { get; set; }
        public bool IsActive { get; set; } = false;
    }
}
