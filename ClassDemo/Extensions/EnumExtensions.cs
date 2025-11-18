using System.ComponentModel;
using System.Reflection;

namespace ClassDemo.Extensions;

public static class Extensions
{
    public static string GetDescription(this Enum value)
    {
        return value
            .GetType()
            .GetField(value.ToString())?
            .GetCustomAttributes<DescriptionAttribute>()
            .FirstOrDefault()?
            .Description ?? "";
    }
}
