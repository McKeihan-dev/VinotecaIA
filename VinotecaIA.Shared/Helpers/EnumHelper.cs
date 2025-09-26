using System;
using System.ComponentModel;
using System.Reflection;

namespace VinotecaIA.Shared.Helpers
{
    public static class EnumHelper
    {
        public static string GetDescription(Enum value)
        {
            ArgumentNullException.ThrowIfNull(value);
            FieldInfo fi = value.GetType().GetField(value.ToString());
            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length > 0)
            {
                return attributes[0].Description;
            }
            else
            {
                return value.ToString();
            }
        }
    }
}