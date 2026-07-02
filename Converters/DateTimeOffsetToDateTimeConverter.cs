using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace StudySmart.Converters;

    public sealed class DateTimeOffsetToDateTimeConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTimeOffset dto)
            return dto.DateTime;

        if (value is DateTime dt)
            return dt;

        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime dt)
        {
            var destType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (destType == typeof(DateTimeOffset))
            {
                return new DateTimeOffset(dt);
            }

            if (destType == typeof(DateTime))
            {
                return dt;
            }

            return dt;
        }

        if (value is DateTimeOffset dto)
        {
            var destType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (destType == typeof(DateTime))
            {
                return dto.DateTime;
            }

            if (destType == typeof(DateTimeOffset))
            {
                return dto;
            }

            return dto;
        }

        return null;
    }
}
