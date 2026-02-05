using System.Runtime.Serialization;

namespace mogaERP.Domain.Enums;
public enum ReceiptType
{
    [EnumMember(Value = "استلام من مورد")]
    Supplier,

    [EnumMember(Value = "استلام من مخزن اخر")]
    StoreTransfer,

    [EnumMember(Value = "مرتجع مبيعات")]
    SalesReturn,

    [EnumMember(Value = "تصنيع")]
    Manufacturing,

    [EnumMember(Value = "زيادة جرد")]
    SurplusFromStockCount,
}