using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Enums
{
    public enum JobTypes
    {
        [EnumMember(Value = "دوام كامل")]
        FullTime,
        [EnumMember(Value = "دوام جزئي")]
        PartTime,
        [EnumMember(Value = "متدرب")]
        Intern,
        [EnumMember(Value = "عن بُعد")]
        Remotely,
    }
}
