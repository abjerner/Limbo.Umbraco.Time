using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;

// ReSharper disable UnassignedGetOnlyAutoProperty
#pragma warning disable CS8618

namespace TestProject1;

public class DummyPropertyType : IPublishedPropertyType {

    public static DummyPropertyType Create(string editorAlias, string editorUiAlias, object? config) {

        PublishedDataType dataType = new(0, editorAlias, editorUiAlias, new Lazy<object?>(config));

        DummyPropertyType propertyType = new() {
            Alias = "hello",
            DataType = dataType,
            EditorAlias = editorAlias,
            EditorUiAlias = editorUiAlias
        };

        return propertyType;

    }

    public bool? IsValue(object? value, PropertyValueLevel level) {
        throw new NotImplementedException();
    }

    public object ConvertSourceToInter(IPublishedElement owner, object? source, bool preview) {
        throw new NotImplementedException();
    }

    public object ConvertInterToObject(IPublishedElement owner, PropertyCacheLevel referenceCacheLevel, object? inter,
        bool preview) {
        throw new NotImplementedException();
    }

    public object ConvertInterToDeliveryApiObject(IPublishedElement owner, PropertyCacheLevel referenceCacheLevel, object? inter, bool preview, bool expanding) {
        throw new NotImplementedException();
    }

    public IPublishedContentType? ContentType { get; }
    public required PublishedDataType DataType { get; init; }

    public required string Alias { get; init; }
    public required string EditorAlias { get; init; }
    public required string EditorUiAlias { get; init; }

    public bool IsUserProperty { get; }
    public ContentVariation Variations { get; }
    public PropertyCacheLevel CacheLevel { get; }
    public PropertyCacheLevel DeliveryApiCacheLevel { get; }
    public Type ModelClrType { get; }
    public Type? ClrType { get; }
}