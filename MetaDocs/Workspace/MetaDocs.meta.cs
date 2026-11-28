#nullable enable
using System;
using System.Collections.Generic;

namespace MetaDocs;

public sealed partial class DocumentationComponentTemplate
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? TemplateText { get; set; }
    public DocumentationComponentTemplateType DocumentationComponentTemplateType { get; set; } = null!;
    public DocumentationTheme DocumentationTheme { get; set; } = null!;
    public DocumentationComponentTemplate? PreviousComponent { get; set; }
}

public sealed partial class DocumentationComponentTemplateType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationEntityImportSpec
{
    public string Id { get; set; } = null!;
    public string? DisplayNameProperty { get; set; }
    public string EntityName { get; set; } = null!;
    public string IncludeInstances { get; set; } = null!;
    public string ReviewStatus { get; set; } = null!;
    public string? SummaryProperty { get; set; }
    public DocumentationInstanceImportSpec DocumentationInstanceImportSpec { get; set; } = null!;
}

public sealed partial class DocumentationFact
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? SourceFingerprint { get; set; }
    public string Status { get; set; } = null!;
    public string? Value { get; set; }
    public DocumentationFactType DocumentationFactType { get; set; } = null!;
    public DocumentationImportBatch DocumentationImportBatch { get; set; } = null!;
    public DocumentationSource DocumentationSource { get; set; } = null!;
    public DocumentationSubject DocumentationSubject { get; set; } = null!;
    public DocumentationValueType DocumentationValueType { get; set; } = null!;
}

public sealed partial class DocumentationFactType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationImportBatch
{
    public string Id { get; set; } = null!;
    public string ImportedAt { get; set; } = null!;
    public string ImporterId { get; set; } = null!;
    public string ImporterVersion { get; set; } = null!;
    public string? SourceFingerprint { get; set; }
    public string Status { get; set; } = null!;
    public DocumentationSource DocumentationSource { get; set; } = null!;
}

public sealed partial class DocumentationInstanceImportSpec
{
    public string Id { get; set; } = null!;
    public string IncludeInstances { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string SafetyStatus { get; set; } = null!;
    public DocumentationSource? DocumentationSource { get; set; }
}

public sealed partial class DocumentationLayout
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public DocumentationLayoutType DocumentationLayoutType { get; set; } = null!;
    public DocumentationTheme DocumentationTheme { get; set; } = null!;
    public DocumentationLayout? PreviousLayout { get; set; }
}

public sealed partial class DocumentationLayoutType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationNarrative
{
    public string Id { get; set; } = null!;
    public string? Body { get; set; }
    public string? LastReviewedImportBatchId { get; set; }
    public string Origin { get; set; } = null!;
    public string ReviewStatus { get; set; } = null!;
    public string Slot { get; set; } = null!;
    public string? Title { get; set; }
    public DocumentationSubject DocumentationSubject { get; set; } = null!;
    public DocumentationNarrative? PreviousNarrative { get; set; }
}

public sealed partial class DocumentationPropertyImportSpec
{
    public string Id { get; set; } = null!;
    public string Include { get; set; } = null!;
    public string PropertyName { get; set; } = null!;
    public string ReviewStatus { get; set; } = null!;
    public DocumentationEntityImportSpec DocumentationEntityImportSpec { get; set; } = null!;
}

public sealed partial class DocumentationRelationship
{
    public string Id { get; set; } = null!;
    public DocumentationImportBatch DocumentationImportBatch { get; set; } = null!;
    public DocumentationRelationshipType DocumentationRelationshipType { get; set; } = null!;
    public DocumentationSource DocumentationSource { get; set; } = null!;
    public DocumentationSubject FromSubject { get; set; } = null!;
    public DocumentationRelationship? PreviousRelationship { get; set; }
    public DocumentationSubject ToSubject { get; set; } = null!;
}

public sealed partial class DocumentationRelationshipImportSpec
{
    public string Id { get; set; } = null!;
    public string Include { get; set; } = null!;
    public string RelationshipSelector { get; set; } = null!;
    public string ReviewStatus { get; set; } = null!;
    public DocumentationEntityImportSpec DocumentationEntityImportSpec { get; set; } = null!;
}

public sealed partial class DocumentationRelationshipType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationSource
{
    public string Id { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string? ImportedAt { get; set; }
    public string? ImporterId { get; set; }
    public string? Locator { get; set; }
    public string? SourceFingerprint { get; set; }
    public string Status { get; set; } = null!;
    public DocumentationSourceType DocumentationSourceType { get; set; } = null!;
    public DocumentationWorkspace? DocumentationWorkspace { get; set; }
}

public sealed partial class DocumentationSourceType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationSubject
{
    public string Id { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string? DisplayPath { get; set; }
    public string? NativeId { get; set; }
    public string? SourceTypeName { get; set; }
    public string Status { get; set; } = null!;
    public string? Summary { get; set; }
    public DocumentationSource DocumentationSource { get; set; } = null!;
    public DocumentationSubjectType DocumentationSubjectType { get; set; } = null!;
    public DocumentationSubject? ParentSubject { get; set; }
    public DocumentationSubject? PreviousSubject { get; set; }
}

public sealed partial class DocumentationSubjectAlias
{
    public string Id { get; set; } = null!;
    public string Alias { get; set; } = null!;
    public string? Reason { get; set; }
    public DocumentationSubject DocumentationSubject { get; set; } = null!;
}

public sealed partial class DocumentationSubjectType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationTemplate
{
    public string Id { get; set; } = null!;
    public string? Html { get; set; }
    public string Name { get; set; } = null!;
    public string? SourceUrl { get; set; }
    public DocumentationTemplateType DocumentationTemplateType { get; set; } = null!;
    public DocumentationTheme DocumentationTheme { get; set; } = null!;
    public DocumentationTemplate? PreviousTemplate { get; set; }
}

public sealed partial class DocumentationTemplateRegion
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public DocumentationTemplate DocumentationTemplate { get; set; } = null!;
    public DocumentationTemplateRegionType DocumentationTemplateRegionType { get; set; } = null!;
    public DocumentationTemplateRegion? PreviousRegion { get; set; }
}

public sealed partial class DocumentationTemplateRegionType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationTemplateType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationTheme
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? RenderOptions { get; set; }
    public string? Version { get; set; }
}

public sealed partial class DocumentationThemeAsset
{
    public string Id { get; set; } = null!;
    public string? Content { get; set; }
    public string? Hash { get; set; }
    public string? Href { get; set; }
    public string? MediaType { get; set; }
    public string Name { get; set; } = null!;
    public DocumentationThemeAssetType DocumentationThemeAssetType { get; set; } = null!;
    public DocumentationTheme DocumentationTheme { get; set; } = null!;
    public DocumentationThemeAsset? PreviousAsset { get; set; }
}

public sealed partial class DocumentationThemeAssetType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationValueType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationView
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Summary { get; set; }
    public string? Title { get; set; }
    public DocumentationViewType DocumentationViewType { get; set; } = null!;
    public DocumentationSubject? RootSubject { get; set; }
}

public sealed partial class DocumentationViewNode
{
    public string Id { get; set; } = null!;
    public string? ParentNodeId { get; set; }
    public string? Selection { get; set; }
    public string Title { get; set; } = null!;
    public DocumentationSubject? DocumentationSubject { get; set; }
    public DocumentationView DocumentationView { get; set; } = null!;
    public DocumentationViewNode? PreviousNode { get; set; }
}

public sealed partial class DocumentationViewType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class DocumentationWorkspace
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Summary { get; set; }
    public DocumentationWorkspaceType DocumentationWorkspaceType { get; set; } = null!;
}

public sealed partial class DocumentationWorkspaceType
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class MetaDocsModel
{
    public static MetaDocsModel CreateEmpty() => new();

    public List<DocumentationComponentTemplate> DocumentationComponentTemplateList { get; set; } = new();
    public RecordCollection<DocumentationComponentTemplate> DocumentationComponentTemplates => new(this, static model => model.DocumentationComponentTemplateList, static record => record.Id);

    public List<DocumentationComponentTemplateType> DocumentationComponentTemplateTypeList { get; set; } = new();
    public RecordCollection<DocumentationComponentTemplateType> DocumentationComponentTemplateTypes => new(this, static model => model.DocumentationComponentTemplateTypeList, static record => record.Id);

    public List<DocumentationEntityImportSpec> DocumentationEntityImportSpecList { get; set; } = new();
    public RecordCollection<DocumentationEntityImportSpec> DocumentationEntityImportSpecs => new(this, static model => model.DocumentationEntityImportSpecList, static record => record.Id);

    public List<DocumentationFact> DocumentationFactList { get; set; } = new();
    public RecordCollection<DocumentationFact> DocumentationFacts => new(this, static model => model.DocumentationFactList, static record => record.Id);

    public List<DocumentationFactType> DocumentationFactTypeList { get; set; } = new();
    public RecordCollection<DocumentationFactType> DocumentationFactTypes => new(this, static model => model.DocumentationFactTypeList, static record => record.Id);

    public List<DocumentationImportBatch> DocumentationImportBatchList { get; set; } = new();
    public RecordCollection<DocumentationImportBatch> DocumentationImportBatchs => new(this, static model => model.DocumentationImportBatchList, static record => record.Id);

    public List<DocumentationInstanceImportSpec> DocumentationInstanceImportSpecList { get; set; } = new();
    public RecordCollection<DocumentationInstanceImportSpec> DocumentationInstanceImportSpecs => new(this, static model => model.DocumentationInstanceImportSpecList, static record => record.Id);

    public List<DocumentationLayout> DocumentationLayoutList { get; set; } = new();
    public RecordCollection<DocumentationLayout> DocumentationLayouts => new(this, static model => model.DocumentationLayoutList, static record => record.Id);

    public List<DocumentationLayoutType> DocumentationLayoutTypeList { get; set; } = new();
    public RecordCollection<DocumentationLayoutType> DocumentationLayoutTypes => new(this, static model => model.DocumentationLayoutTypeList, static record => record.Id);

    public List<DocumentationNarrative> DocumentationNarrativeList { get; set; } = new();
    public RecordCollection<DocumentationNarrative> DocumentationNarratives => new(this, static model => model.DocumentationNarrativeList, static record => record.Id);

    public List<DocumentationPropertyImportSpec> DocumentationPropertyImportSpecList { get; set; } = new();
    public RecordCollection<DocumentationPropertyImportSpec> DocumentationPropertyImportSpecs => new(this, static model => model.DocumentationPropertyImportSpecList, static record => record.Id);

    public List<DocumentationRelationship> DocumentationRelationshipList { get; set; } = new();
    public RecordCollection<DocumentationRelationship> DocumentationRelationships => new(this, static model => model.DocumentationRelationshipList, static record => record.Id);

    public List<DocumentationRelationshipImportSpec> DocumentationRelationshipImportSpecList { get; set; } = new();
    public RecordCollection<DocumentationRelationshipImportSpec> DocumentationRelationshipImportSpecs => new(this, static model => model.DocumentationRelationshipImportSpecList, static record => record.Id);

    public List<DocumentationRelationshipType> DocumentationRelationshipTypeList { get; set; } = new();
    public RecordCollection<DocumentationRelationshipType> DocumentationRelationshipTypes => new(this, static model => model.DocumentationRelationshipTypeList, static record => record.Id);

    public List<DocumentationSource> DocumentationSourceList { get; set; } = new();
    public RecordCollection<DocumentationSource> DocumentationSources => new(this, static model => model.DocumentationSourceList, static record => record.Id);

    public List<DocumentationSourceType> DocumentationSourceTypeList { get; set; } = new();
    public RecordCollection<DocumentationSourceType> DocumentationSourceTypes => new(this, static model => model.DocumentationSourceTypeList, static record => record.Id);

    public List<DocumentationSubject> DocumentationSubjectList { get; set; } = new();
    public RecordCollection<DocumentationSubject> DocumentationSubjects => new(this, static model => model.DocumentationSubjectList, static record => record.Id);

    public List<DocumentationSubjectAlias> DocumentationSubjectAliasList { get; set; } = new();
    public RecordCollection<DocumentationSubjectAlias> DocumentationSubjectAliass => new(this, static model => model.DocumentationSubjectAliasList, static record => record.Id);

    public List<DocumentationSubjectType> DocumentationSubjectTypeList { get; set; } = new();
    public RecordCollection<DocumentationSubjectType> DocumentationSubjectTypes => new(this, static model => model.DocumentationSubjectTypeList, static record => record.Id);

    public List<DocumentationTemplate> DocumentationTemplateList { get; set; } = new();
    public RecordCollection<DocumentationTemplate> DocumentationTemplates => new(this, static model => model.DocumentationTemplateList, static record => record.Id);

    public List<DocumentationTemplateRegion> DocumentationTemplateRegionList { get; set; } = new();
    public RecordCollection<DocumentationTemplateRegion> DocumentationTemplateRegions => new(this, static model => model.DocumentationTemplateRegionList, static record => record.Id);

    public List<DocumentationTemplateRegionType> DocumentationTemplateRegionTypeList { get; set; } = new();
    public RecordCollection<DocumentationTemplateRegionType> DocumentationTemplateRegionTypes => new(this, static model => model.DocumentationTemplateRegionTypeList, static record => record.Id);

    public List<DocumentationTemplateType> DocumentationTemplateTypeList { get; set; } = new();
    public RecordCollection<DocumentationTemplateType> DocumentationTemplateTypes => new(this, static model => model.DocumentationTemplateTypeList, static record => record.Id);

    public List<DocumentationTheme> DocumentationThemeList { get; set; } = new();
    public RecordCollection<DocumentationTheme> DocumentationThemes => new(this, static model => model.DocumentationThemeList, static record => record.Id);

    public List<DocumentationThemeAsset> DocumentationThemeAssetList { get; set; } = new();
    public RecordCollection<DocumentationThemeAsset> DocumentationThemeAssets => new(this, static model => model.DocumentationThemeAssetList, static record => record.Id);

    public List<DocumentationThemeAssetType> DocumentationThemeAssetTypeList { get; set; } = new();
    public RecordCollection<DocumentationThemeAssetType> DocumentationThemeAssetTypes => new(this, static model => model.DocumentationThemeAssetTypeList, static record => record.Id);

    public List<DocumentationValueType> DocumentationValueTypeList { get; set; } = new();
    public RecordCollection<DocumentationValueType> DocumentationValueTypes => new(this, static model => model.DocumentationValueTypeList, static record => record.Id);

    public List<DocumentationView> DocumentationViewList { get; set; } = new();
    public RecordCollection<DocumentationView> DocumentationViews => new(this, static model => model.DocumentationViewList, static record => record.Id);

    public List<DocumentationViewNode> DocumentationViewNodeList { get; set; } = new();
    public RecordCollection<DocumentationViewNode> DocumentationViewNodes => new(this, static model => model.DocumentationViewNodeList, static record => record.Id);

    public List<DocumentationViewType> DocumentationViewTypeList { get; set; } = new();
    public RecordCollection<DocumentationViewType> DocumentationViewTypes => new(this, static model => model.DocumentationViewTypeList, static record => record.Id);

    public List<DocumentationWorkspace> DocumentationWorkspaceList { get; set; } = new();
    public RecordCollection<DocumentationWorkspace> DocumentationWorkspaces => new(this, static model => model.DocumentationWorkspaceList, static record => record.Id);

    public List<DocumentationWorkspaceType> DocumentationWorkspaceTypeList { get; set; } = new();
    public RecordCollection<DocumentationWorkspaceType> DocumentationWorkspaceTypes => new(this, static model => model.DocumentationWorkspaceTypeList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaDocsModel model,
        global::System.Func<MetaDocsModel, List<T>> getRecords,
        global::System.Func<T, string> getId) : IReadOnlyList<T>
    {
        private List<T> Records => getRecords(model);

        public int Count => Records.Count;
        public T this[int index] => Records[index];
        public T this[string id]
        {
            get
            {
                foreach (var record in Records)
                {
                    if (global::System.StringComparer.OrdinalIgnoreCase.Equals(getId(record), id))
                        return record;
                }

                throw new KeyNotFoundException($"Record '{id}' was not found.");
            }
        }

        public void Add(T record) => Records.Add(record);
        public IEnumerator<T> GetEnumerator() => Records.GetEnumerator();
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() =>
            GetEnumerator();
    }
}

public static partial class MetaDocsInstance
{
    public static MetaDocsModel Create()
    {
        var model = MetaDocsModel.CreateEmpty();

        return model;
    }
}
