using Limbo.Umbraco.Time.PropertyEditors.DateTime;
using Limbo.Umbraco.Time.Providers;
using Skybrud.Essentials.Exceptions;
using Skybrud.Essentials.Strings.Extensions;
using Skybrud.Essentials.Time;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using DateTimeConfiguration = Limbo.Umbraco.Time.PropertyEditors.DateTime.DateTimeConfiguration;
using DateTimePropertyEditor = Limbo.Umbraco.Time.PropertyEditors.DateTime.DateTimePropertyEditor;

namespace TestProject1;

[TestClass]
public sealed class DateTimeTests {

    [TestMethod]
    public void FromDateTime() {

        DateTimeConfiguration config = new() {
            ValueType = "EssentialsTime"
        };

        DateTime source = new(2026, 12, 17, 16, 38, 19, DateTimeKind.Unspecified);

        DateTimeValueConverter converter = new(new DefaultTimeZoneProvider());

        IPublishedElement owner = null!;
        IPublishedPropertyType propertyType = DummyPropertyType.Create(DateTimePropertyEditor.EditorAlias, DateTimePropertyEditor.EditorUiAlias, config);

        object? inter = converter.ConvertSourceToIntermediate(owner, propertyType, source, false);

        Assert.IsNotNull(inter);
        Assert.IsInstanceOfType<DateTime>(inter);

        object? result = converter.ConvertIntermediateToObject(owner, propertyType, PropertyCacheLevel.None, inter, false);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType<EssentialsTime>(result);

        if (result is not EssentialsTime time) throw new BjernerSaysNoException();

        Assert.AreEqual("2026-12-17T17:38:19.0000000+01:00", time.ToInvariantString());

    }

    [TestMethod]
    public void FromString() {

        DateTimeConfiguration config = new() {
            ValueType = "EssentialsTime"
        };

        const string source = "2026-12-17T16:38:19";

        DateTimeValueConverter converter = new(new DefaultTimeZoneProvider());

        IPublishedElement owner = null!;
        IPublishedPropertyType propertyType = DummyPropertyType.Create(DateTimePropertyEditor.EditorAlias, DateTimePropertyEditor.EditorUiAlias, config);

        object? inter = converter.ConvertSourceToIntermediate(owner, propertyType, source, false);

        Assert.IsNotNull(inter);
        Assert.IsInstanceOfType<DateTime>(inter);

        object? result = converter.ConvertIntermediateToObject(owner, propertyType, PropertyCacheLevel.None, inter, false);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType<EssentialsTime>(result);

        if (result is not EssentialsTime time) throw new BjernerSaysNoException();

        Assert.AreEqual("2026-12-17T17:38:19.0000000+01:00", time.ToInvariantString());

    }

}