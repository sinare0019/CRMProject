using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CRM.Common.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum value)
        {
            FieldInfo fieldInfo = value.GetType().GetField(value.ToString());

            if (fieldInfo == null)
            {
                return value.ToString();
            }

            DisplayAttribute attribute = fieldInfo.GetCustomAttribute<DisplayAttribute>();

            if (attribute == null)
            {
                return value.ToString();
            }

            return attribute.Name;
        }
    }
}
