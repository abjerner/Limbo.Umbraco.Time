using Limbo.Umbraco.Time.PropertyEditors.DateOnly;
using Skybrud.Essentials.Exceptions;
using Skybrud.Essentials.Strings.Extensions;
using Skybrud.Essentials.Time;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using DateOnlyPropertyEditor = Limbo.Umbraco.Time.PropertyEditors.DateOnly.DateOnlyPropertyEditor;

namespace TestProject1;

[TestClass]
public sealed class DateOnlyTests {

    [TestMethod]
    public void FromDateTime() {

        DateOnlyConfiguration config = new() { ValueType = "EssentialsDate" };

        DateTime source = new(2026, 12, 17, 16, 38, 19, DateTimeKind.Unspecified);

        DateOnlyValueConverter converter = new();

        IPublishedElement owner = null!;
        IPublishedPropertyType propertyType = DummyPropertyType.Create(DateOnlyPropertyEditor.EditorAlias, DateOnlyPropertyEditor.EditorUiAlias, config);

        object? inter = converter.ConvertSourceToIntermediate(owner, propertyType, source, false);

        Assert.IsNotNull(inter);
        Assert.IsInstanceOfType<DateTime>(inter);

        object? result = converter.ConvertIntermediateToObject(owner, propertyType, PropertyCacheLevel.None, inter, false);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType<EssentialsDate>(result);

        if (result is not EssentialsDate date) throw new BjernerSaysNoException();

        Assert.AreEqual("2026-12-17", date.ToInvariantString());

    }

    [TestMethod]
    public void FromString() {

        DateOnlyConfiguration config = new() { ValueType = "EssentialsDate" };

        const string source = "2026-12-17T16:38:19";

        DateOnlyValueConverter converter = new();

        IPublishedElement owner = null!;
        IPublishedPropertyType propertyType = DummyPropertyType.Create(DateOnlyPropertyEditor.EditorAlias, DateOnlyPropertyEditor.EditorUiAlias, config);

        object? inter = converter.ConvertSourceToIntermediate(owner, propertyType, source, false);

        Assert.IsNotNull(inter);
        Assert.IsInstanceOfType<DateTime>(inter);

        object? result = converter.ConvertIntermediateToObject(owner, propertyType, PropertyCacheLevel.None, inter, false);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType<EssentialsDate>(result);

        if (result is not EssentialsDate date) throw new BjernerSaysNoException();

        Assert.AreEqual("2026-12-17", date.ToInvariantString());

    }

}