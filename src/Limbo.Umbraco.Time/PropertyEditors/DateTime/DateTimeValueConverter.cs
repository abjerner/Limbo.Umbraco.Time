using System;
using System.Data.SqlTypes;
using Limbo.Umbraco.Time.Models.TimeZones;
using Limbo.Umbraco.Time.Providers;
using Skybrud.Essentials.Time;
using Skybrud.Essentials.Time.Iso8601;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Extensions;

#pragma warning disable IDE0066
#pragma warning disable 1591

namespace Limbo.Umbraco.Time.PropertyEditors.DateTime;

public class DateTimeValueConverter : PropertyValueConverterBase {

    private readonly ITimeZoneProvider _timeZoneProvider;

    #region Constructors

    public DateTimeValueConverter(ITimeZoneProvider timeZoneProvider) {
        _timeZoneProvider = timeZoneProvider;
    }

    #endregion

    #region Member methods

    public override bool IsConverter(IPublishedPropertyType propertyType) {
        return propertyType.EditorAlias.InvariantEquals(DateTimePropertyEditor.EditorAlias);
    }

    public override PropertyCacheLevel GetPropertyCacheLevel(IPublishedPropertyType propertyType) {
        return PropertyCacheLevel.Element;
    }

    public override object? ConvertSourceToIntermediate(IPublishedElement owner, IPublishedPropertyType propertyType, object? source, bool preview) {

        switch (source) {

            // Just return right away for null values
            case null:
                return null;

            // If the property is part of a block, "source" will be a string
            // value that we need to parse manually
            case string str:
                return Iso8601Utils.Parse(str).DateTime;

            // If the property is part of a content, media or member node, the value will already be an instance of DateTime, so we can just return it right away
            case System.DateTime dt:
                return dt;

            // This shouldn't happen. If it does, we can just return the value "as-is"
            default:
                return source;

        }

    }

    public override object? ConvertIntermediateToObject(IPublishedElement owner, IPublishedPropertyType propertyType, PropertyCacheLevel referenceCacheLevel, object? inter, bool preview) {

        // Get the configuration
        DateTimeConfiguration? config = propertyType.DataType.ConfigurationAs<DateTimeConfiguration>();

        // Is the data type nullable?
        bool nullable = config?.IsNullable ?? true;

        return config?.ValueType switch {
            "DateTime" => ConvertToDateTime(inter, nullable),
            "DateTimeOffset" => ConvertToDateTimeOffset(inter, nullable, config),
            "EssentialsDate" => ConvertToEssentialsDate(inter, nullable, config),
            _ => ConvertToEssentialsTime(inter, nullable, config)
        };

    }

    public override Type GetPropertyValueType(IPublishedPropertyType propertyType) {

        // Get the configuration
        DateTimeConfiguration? config = propertyType.DataType.ConfigurationAs<DateTimeConfiguration>();

        // Is the data type nullable?
        bool nullable = config?.IsNullable ?? true;

        // Return the selected value type
        return config?.ValueType switch {
            "EssentialsDate" => typeof(EssentialsDate),
            "DateTime" => nullable ? typeof(System.DateTime?) : typeof(System.DateTime),
            "DateTimeOffset" => nullable ? typeof(DateTimeOffset?) : typeof(DateTimeOffset),
            _ => typeof(EssentialsTime)
        };

    }



    /// <summary>
    /// Gets the default property value based on the specified <paramref name="config"/>.
    /// </summary>
    /// <param name="config">The configuration of the property editor.</param>
    /// <returns>The default value, or <see langword="null"/> if the configuration supports nullable values.</returns>
    public virtual object? GetDefaultValue(DateTimeConfiguration config) {
        if (config.IsNullable) return null;
        return config.ValueType switch {
            "DateTime" => System.DateTime.MinValue,
            "DateTimeOffset" => DateTimeOffset.MinValue,
            "EssentialsDate" => EssentialsDate.MinValue,
            "EssentialsTime" => EssentialsTime.MinValue,
            _ => EssentialsTime.MinValue
        };
    }

    private TimeZoneInfo GetTimeZoneInfo(DateTimeConfiguration? config) {
        if (string.IsNullOrWhiteSpace(config?.TimeZone)) return TimeZoneInfo.Local;
        return _timeZoneProvider.TryGetTimeZone(config.TimeZone, out ITimeZone? result) ? result.TimeZoneInfo : TimeZoneInfo.Local;
    }

    private static System.DateTime? ConvertToDateTime(object? inter, bool nullable) {

        if (inter is not System.DateTime date) return nullable ? null : System.DateTime.MinValue;

        if (date == System.DateTime.MinValue) return nullable ? null : System.DateTime.MinValue;

        // Fix the "Kind" if needed
        TimePackageUtils.FixDateTimeKind(ref date);

        return date.ToLocalTime();

    }

    private DateTimeOffset? ConvertToDateTimeOffset(object? inter, bool nullable, DateTimeConfiguration? config) {

        if (inter is not System.DateTime date) return nullable ? null : DateTimeOffset.MinValue;

        if (date == System.DateTime.MinValue) return nullable ? null : DateTimeOffset.MinValue;

        // Fix the "Kind" if needed
        TimePackageUtils.FixDateTimeKind(ref date);

        return ConvertToEssentialsTime(inter, nullable, config)!.DateTimeOffset;

    }

    private EssentialsDate? ConvertToEssentialsDate(object? inter, bool nullable, DateTimeConfiguration? config) {

        if (inter is not System.DateTime date) return nullable ? null : EssentialsDate.MinValue;

        if (date == System.DateTime.MinValue) return nullable ? null : EssentialsDate.MinValue;

        // Fix the "Kind" if needed
        TimePackageUtils.FixDateTimeKind(ref date);

        return new EssentialsDate(ConvertToEssentialsTime(inter, nullable, config)!);

    }

    private EssentialsTime? ConvertToEssentialsTime(object? inter, bool nullable, DateTimeConfiguration? config) {

        if (inter is not System.DateTime date) return nullable ? null : EssentialsTime.MinValue;

        if (date == System.DateTime.MinValue) return nullable ? null : EssentialsTime.MinValue;

        // Fix the "Kind" if needed
        TimePackageUtils.FixDateTimeKind(ref date);

        // Find the selected time zone
        TimeZoneInfo timeZone = GetTimeZoneInfo(config);

        // Convert to UNIX time from the specified seconds
        EssentialsTime timestamp = new(date, timeZone);

        return timestamp;

    }

    #endregion

}