using System.ComponentModel;

namespace ClassDemo.Enums;

public enum Policy
{
    [Description(Const.Policy.AdminAndManager)]
    AdminAndManager,

    [Description(Const.Policy.AdminOrManager)]
    AdminOrManager,
}
