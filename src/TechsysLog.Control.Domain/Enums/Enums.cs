using System.Reflection;

namespace TechsysLog.Control.Domain.Enums;

public static class Enums
{
    public static string ObterDescricao(this Enum enumValue)
    {
        string output = null;
        Type type = enumValue.GetType();
        FieldInfo fi = type.GetField(enumValue.ToString());
        var attrs = fi.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];
        if (attrs.Length > 0)
        {
            output = attrs[0].Description;
        }

        return output;
    }

    public static IDictionary<T, string> ObterEnumValoresDescricao<T>(this Type type) where T : struct, IConvertible
    {
        if (type.IsEnum)
        {
            return type.GetEnumValues()
                .OfType<T>()
                .ToDictionary(
                    key => key,
                    val => (val as Enum).ObterDescricao()
                );
        }

        return new Dictionary<T, string>();
    }
}
