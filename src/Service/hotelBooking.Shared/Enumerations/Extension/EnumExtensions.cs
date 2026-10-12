using hotelBooking.Shared.Enumerations.Extension.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace hotelBooking.Shared.Enumerations.Extension
{
    public static class EnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            Type type = value.GetType();
            string name = Enum.GetName(type, value);
            if (name != null)
            {
                FieldInfo field = type.GetField(name);
                if (field != null)
                {
                    DescriptionAttribute attr =
                           Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
                    if (attr != null)
                    {
                        return attr.Description;
                    }
                }
            }
            return null;
        }
        public static string GetDisplayDescription(this System.Enum enumValue)
        {
            var memberInfo = enumValue.GetType().GetMember(enumValue.ToString());
            if (memberInfo != null && memberInfo.Length > 0)
            {
                var attributes = memberInfo[0].GetCustomAttributes(typeof(DisplayAttribute), false);
                if (attributes != null && attributes.Length > 0)
                {
                    return ((DisplayAttribute)attributes[0]).Description;
                }
            }
            return enumValue.ToString(); // Fallback to default name if no Display attribute is found
        }

        public static List<EnumDropdownModel> ToDropdownList<TEnum>(this TEnum obj) where TEnum : struct, IComparable, IFormattable, IConvertible
        {
            return Enum.GetValues(typeof(TEnum))
            .OfType<Enum>()
            .Select(x => new EnumDropdownModel
            {
                Id = (Convert.ToInt32(x)),
                Text = Enum.GetName(typeof(TEnum), x).ToString()
            }).ToList();
        }
    }
}
