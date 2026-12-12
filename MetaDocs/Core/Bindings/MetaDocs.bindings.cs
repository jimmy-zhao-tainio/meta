// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaDocs;
public sealed class MetaDocsWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaDocs.MetaDocsModel>
{
    public global::MetaDocs.MetaDocsModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaDocs", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaDocs' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaDocs.MetaDocsModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationComponentTemplate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationComponentTemplate"))
        {
            var row = new global::MetaDocs.DocumentationComponentTemplate
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.TemplateText = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "TemplateText");
            typed.DocumentationComponentTemplateList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationComponentTemplateType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationComponentTemplateType"))
        {
            var row = new global::MetaDocs.DocumentationComponentTemplateType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationComponentTemplateTypeList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationEntityImportSpec>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationEntityImportSpec"))
        {
            var row = new global::MetaDocs.DocumentationEntityImportSpec
            {
                Id = source.Id
            };
            row.DisplayNameProperty = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DisplayNameProperty");
            row.EntityName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EntityName");
            row.IncludeInstances = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "IncludeInstances");
            row.ReviewStatus = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ReviewStatus");
            row.SummaryProperty = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SummaryProperty");
            typed.DocumentationEntityImportSpecList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationFact>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationFact"))
        {
            var row = new global::MetaDocs.DocumentationFact
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.SourceFingerprint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceFingerprint");
            row.Status = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Status");
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Value");
            typed.DocumentationFactList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationFactType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationFactType"))
        {
            var row = new global::MetaDocs.DocumentationFactType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationFactTypeList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationImportBatch>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationImportBatch"))
        {
            var row = new global::MetaDocs.DocumentationImportBatch
            {
                Id = source.Id
            };
            row.ImportedAt = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ImportedAt");
            row.ImporterId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ImporterId");
            row.ImporterVersion = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ImporterVersion");
            row.SourceFingerprint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceFingerprint");
            row.Status = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Status");
            typed.DocumentationImportBatchList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationInstanceImportSpec>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationInstanceImportSpec"))
        {
            var row = new global::MetaDocs.DocumentationInstanceImportSpec
            {
                Id = source.Id
            };
            row.IncludeInstances = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "IncludeInstances");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.SafetyStatus = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SafetyStatus");
            typed.DocumentationInstanceImportSpecList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationLayout>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationLayout"))
        {
            var row = new global::MetaDocs.DocumentationLayout
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationLayoutList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationLayoutType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationLayoutType"))
        {
            var row = new global::MetaDocs.DocumentationLayoutType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationLayoutTypeList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationNarrative>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationNarrative"))
        {
            var row = new global::MetaDocs.DocumentationNarrative
            {
                Id = source.Id
            };
            row.Body = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Body");
            row.LastReviewedImportBatchId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LastReviewedImportBatchId");
            row.Origin = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Origin");
            row.ReviewStatus = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ReviewStatus");
            row.Slot = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Slot");
            row.Title = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Title");
            typed.DocumentationNarrativeList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationPropertyImportSpec>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationPropertyImportSpec"))
        {
            var row = new global::MetaDocs.DocumentationPropertyImportSpec
            {
                Id = source.Id
            };
            row.Include = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Include");
            row.PropertyName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PropertyName");
            row.ReviewStatus = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ReviewStatus");
            typed.DocumentationPropertyImportSpecList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationRelationship"))
        {
            var row = new global::MetaDocs.DocumentationRelationship
            {
                Id = source.Id
            };
            typed.DocumentationRelationshipList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationRelationshipImportSpec>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationRelationshipImportSpec"))
        {
            var row = new global::MetaDocs.DocumentationRelationshipImportSpec
            {
                Id = source.Id
            };
            row.Include = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Include");
            row.RelationshipSelector = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RelationshipSelector");
            row.ReviewStatus = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ReviewStatus");
            typed.DocumentationRelationshipImportSpecList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationRelationshipType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationRelationshipType"))
        {
            var row = new global::MetaDocs.DocumentationRelationshipType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationRelationshipTypeList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationSource"))
        {
            var row = new global::MetaDocs.DocumentationSource
            {
                Id = source.Id
            };
            row.DisplayName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DisplayName");
            row.ImportedAt = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ImportedAt");
            row.ImporterId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ImporterId");
            row.Locator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Locator");
            row.SourceFingerprint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceFingerprint");
            row.Status = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Status");
            typed.DocumentationSourceList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationSourceType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationSourceType"))
        {
            var row = new global::MetaDocs.DocumentationSourceType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationSourceTypeList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationSubject>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationSubject"))
        {
            var row = new global::MetaDocs.DocumentationSubject
            {
                Id = source.Id
            };
            row.DisplayName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DisplayName");
            row.DisplayPath = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DisplayPath");
            row.NativeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "NativeId");
            row.SourceTypeName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceTypeName");
            row.Status = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Status");
            row.Summary = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Summary");
            typed.DocumentationSubjectList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationSubjectAlias>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationSubjectAlias"))
        {
            var row = new global::MetaDocs.DocumentationSubjectAlias
            {
                Id = source.Id
            };
            row.Alias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Alias");
            row.Reason = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Reason");
            typed.DocumentationSubjectAliasList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationSubjectType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationSubjectType"))
        {
            var row = new global::MetaDocs.DocumentationSubjectType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationSubjectTypeList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationTemplate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationTemplate"))
        {
            var row = new global::MetaDocs.DocumentationTemplate
            {
                Id = source.Id
            };
            row.Html = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Html");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.SourceUrl = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceUrl");
            typed.DocumentationTemplateList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationTemplateRegion>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationTemplateRegion"))
        {
            var row = new global::MetaDocs.DocumentationTemplateRegion
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationTemplateRegionList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationTemplateRegionType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationTemplateRegionType"))
        {
            var row = new global::MetaDocs.DocumentationTemplateRegionType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationTemplateRegionTypeList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationTemplateType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationTemplateType"))
        {
            var row = new global::MetaDocs.DocumentationTemplateType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationTemplateTypeList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationTheme>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationTheme"))
        {
            var row = new global::MetaDocs.DocumentationTheme
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.RenderOptions = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RenderOptions");
            row.Version = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Version");
            typed.DocumentationThemeList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationThemeAsset>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationThemeAsset"))
        {
            var row = new global::MetaDocs.DocumentationThemeAsset
            {
                Id = source.Id
            };
            row.Content = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Content");
            row.Hash = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Hash");
            row.Href = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Href");
            row.MediaType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "MediaType");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationThemeAssetList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationThemeAssetType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationThemeAssetType"))
        {
            var row = new global::MetaDocs.DocumentationThemeAssetType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationThemeAssetTypeList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationValueType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationValueType"))
        {
            var row = new global::MetaDocs.DocumentationValueType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationValueTypeList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationView>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationView"))
        {
            var row = new global::MetaDocs.DocumentationView
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Summary = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Summary");
            row.Title = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Title");
            typed.DocumentationViewList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationViewNode>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationViewNode"))
        {
            var row = new global::MetaDocs.DocumentationViewNode
            {
                Id = source.Id
            };
            row.ParentNodeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ParentNodeId");
            row.Selection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Selection");
            row.Title = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Title");
            typed.DocumentationViewNodeList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationViewType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationViewType"))
        {
            var row = new global::MetaDocs.DocumentationViewType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationViewTypeList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationWorkspace>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationWorkspace"))
        {
            var row = new global::MetaDocs.DocumentationWorkspace
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Summary = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Summary");
            typed.DocumentationWorkspaceList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaDocs.DocumentationWorkspaceType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationWorkspaceType"))
        {
            var row = new global::MetaDocs.DocumentationWorkspaceType
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DocumentationWorkspaceTypeList.Add(row);
            index31.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationComponentTemplate"))
        {
            var row = index0[source.Id];
            row.DocumentationComponentTemplateType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationComponentTemplateTypeId", index1);
            row.DocumentationTheme = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationThemeId", index23);
            row.PreviousComponent = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousComponentId", index0);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationEntityImportSpec"))
        {
            var row = index2[source.Id];
            row.DocumentationInstanceImportSpec = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationInstanceImportSpecId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationFact"))
        {
            var row = index3[source.Id];
            row.DocumentationFactType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationFactTypeId", index4);
            row.DocumentationImportBatch = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationImportBatchId", index5);
            row.DocumentationSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSourceId", index14);
            row.DocumentationSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSubjectId", index16);
            row.DocumentationValueType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationValueTypeId", index26);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationImportBatch"))
        {
            var row = index5[source.Id];
            row.DocumentationSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSourceId", index14);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationInstanceImportSpec"))
        {
            var row = index6[source.Id];
            row.DocumentationSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DocumentationSourceId", index14);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationLayout"))
        {
            var row = index7[source.Id];
            row.DocumentationLayoutType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationLayoutTypeId", index8);
            row.DocumentationTheme = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationThemeId", index23);
            row.PreviousLayout = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousLayoutId", index7);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationNarrative"))
        {
            var row = index9[source.Id];
            row.DocumentationSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSubjectId", index16);
            row.PreviousNarrative = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousNarrativeId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationPropertyImportSpec"))
        {
            var row = index10[source.Id];
            row.DocumentationEntityImportSpec = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationEntityImportSpecId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationRelationship"))
        {
            var row = index11[source.Id];
            row.DocumentationImportBatch = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationImportBatchId", index5);
            row.DocumentationRelationshipType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationRelationshipTypeId", index13);
            row.DocumentationSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSourceId", index14);
            row.FromSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromSubjectId", index16);
            row.PreviousRelationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousRelationshipId", index11);
            row.ToSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ToSubjectId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationRelationshipImportSpec"))
        {
            var row = index12[source.Id];
            row.DocumentationEntityImportSpec = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationEntityImportSpecId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationSource"))
        {
            var row = index14[source.Id];
            row.DocumentationSourceType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSourceTypeId", index15);
            row.DocumentationWorkspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DocumentationWorkspaceId", index30);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationSubject"))
        {
            var row = index16[source.Id];
            row.DocumentationSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSourceId", index14);
            row.DocumentationSubjectType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSubjectTypeId", index18);
            row.ParentSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ParentSubjectId", index16);
            row.PreviousSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousSubjectId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationSubjectAlias"))
        {
            var row = index17[source.Id];
            row.DocumentationSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationSubjectId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationTemplate"))
        {
            var row = index19[source.Id];
            row.DocumentationTemplateType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationTemplateTypeId", index22);
            row.DocumentationTheme = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationThemeId", index23);
            row.PreviousTemplate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousTemplateId", index19);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationTemplateRegion"))
        {
            var row = index20[source.Id];
            row.DocumentationTemplate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationTemplateId", index19);
            row.DocumentationTemplateRegionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationTemplateRegionTypeId", index21);
            row.PreviousRegion = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousRegionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationThemeAsset"))
        {
            var row = index24[source.Id];
            row.DocumentationThemeAssetType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationThemeAssetTypeId", index25);
            row.DocumentationTheme = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationThemeId", index23);
            row.PreviousAsset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousAssetId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationView"))
        {
            var row = index27[source.Id];
            row.DocumentationViewType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationViewTypeId", index29);
            row.RootSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "RootSubjectId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationViewNode"))
        {
            var row = index28[source.Id];
            row.DocumentationSubject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DocumentationSubjectId", index16);
            row.DocumentationView = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationViewId", index27);
            row.PreviousNode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousNodeId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DocumentationWorkspace"))
        {
            var row = index30[source.Id];
            row.DocumentationWorkspaceType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentationWorkspaceTypeId", index31);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaDocs.MetaDocsModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaDocs"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationComponentTemplateList, row => row.Id, "DocumentationComponentTemplate");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationComponentTemplateTypeList, row => row.Id, "DocumentationComponentTemplateType");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationEntityImportSpecList, row => row.Id, "DocumentationEntityImportSpec");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationFactList, row => row.Id, "DocumentationFact");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationFactTypeList, row => row.Id, "DocumentationFactType");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationImportBatchList, row => row.Id, "DocumentationImportBatch");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationInstanceImportSpecList, row => row.Id, "DocumentationInstanceImportSpec");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationLayoutList, row => row.Id, "DocumentationLayout");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationLayoutTypeList, row => row.Id, "DocumentationLayoutType");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationNarrativeList, row => row.Id, "DocumentationNarrative");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationPropertyImportSpecList, row => row.Id, "DocumentationPropertyImportSpec");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationRelationshipList, row => row.Id, "DocumentationRelationship");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationRelationshipImportSpecList, row => row.Id, "DocumentationRelationshipImportSpec");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationRelationshipTypeList, row => row.Id, "DocumentationRelationshipType");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationSourceList, row => row.Id, "DocumentationSource");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationSourceTypeList, row => row.Id, "DocumentationSourceType");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationSubjectList, row => row.Id, "DocumentationSubject");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationSubjectAliasList, row => row.Id, "DocumentationSubjectAlias");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationSubjectTypeList, row => row.Id, "DocumentationSubjectType");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationTemplateList, row => row.Id, "DocumentationTemplate");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationTemplateRegionList, row => row.Id, "DocumentationTemplateRegion");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationTemplateRegionTypeList, row => row.Id, "DocumentationTemplateRegionType");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationTemplateTypeList, row => row.Id, "DocumentationTemplateType");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationThemeList, row => row.Id, "DocumentationTheme");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationThemeAssetList, row => row.Id, "DocumentationThemeAsset");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationThemeAssetTypeList, row => row.Id, "DocumentationThemeAssetType");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationValueTypeList, row => row.Id, "DocumentationValueType");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationViewList, row => row.Id, "DocumentationView");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationViewNodeList, row => row.Id, "DocumentationViewNode");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationViewTypeList, row => row.Id, "DocumentationViewType");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationWorkspaceList, row => row.Id, "DocumentationWorkspace");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentationWorkspaceTypeList, row => row.Id, "DocumentationWorkspaceType");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.TemplateText is not null)
                target.Values.Add("TemplateText", row.TemplateText);
            if (row.DocumentationComponentTemplateType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationComponentTemplateType, row.DocumentationComponentTemplateType.Id, index1, "DocumentationComponentTemplate.DocumentationComponentTemplateType");
                target.RelationshipIds.Add("DocumentationComponentTemplateTypeId", row.DocumentationComponentTemplateType.Id);
            }

            if (row.DocumentationTheme is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationTheme, row.DocumentationTheme.Id, index23, "DocumentationComponentTemplate.DocumentationTheme");
                target.RelationshipIds.Add("DocumentationThemeId", row.DocumentationTheme.Id);
            }

            if (row.PreviousComponent is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousComponent, row.PreviousComponent.Id, index0, "DocumentationComponentTemplate.PreviousComponent");
                target.RelationshipIds.Add("PreviousComponentId", row.PreviousComponent.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationComponentTemplate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationComponentTemplateType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DisplayNameProperty is not null)
                target.Values.Add("DisplayNameProperty", row.DisplayNameProperty);
            if (row.EntityName is not null)
                target.Values.Add("EntityName", row.EntityName);
            if (row.IncludeInstances is not null)
                target.Values.Add("IncludeInstances", row.IncludeInstances);
            if (row.ReviewStatus is not null)
                target.Values.Add("ReviewStatus", row.ReviewStatus);
            if (row.SummaryProperty is not null)
                target.Values.Add("SummaryProperty", row.SummaryProperty);
            if (row.DocumentationInstanceImportSpec is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationInstanceImportSpec, row.DocumentationInstanceImportSpec.Id, index6, "DocumentationEntityImportSpec.DocumentationInstanceImportSpec");
                target.RelationshipIds.Add("DocumentationInstanceImportSpecId", row.DocumentationInstanceImportSpec.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationEntityImportSpec").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.SourceFingerprint is not null)
                target.Values.Add("SourceFingerprint", row.SourceFingerprint);
            if (row.Status is not null)
                target.Values.Add("Status", row.Status);
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.DocumentationFactType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationFactType, row.DocumentationFactType.Id, index4, "DocumentationFact.DocumentationFactType");
                target.RelationshipIds.Add("DocumentationFactTypeId", row.DocumentationFactType.Id);
            }

            if (row.DocumentationImportBatch is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationImportBatch, row.DocumentationImportBatch.Id, index5, "DocumentationFact.DocumentationImportBatch");
                target.RelationshipIds.Add("DocumentationImportBatchId", row.DocumentationImportBatch.Id);
            }

            if (row.DocumentationSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSource, row.DocumentationSource.Id, index14, "DocumentationFact.DocumentationSource");
                target.RelationshipIds.Add("DocumentationSourceId", row.DocumentationSource.Id);
            }

            if (row.DocumentationSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSubject, row.DocumentationSubject.Id, index16, "DocumentationFact.DocumentationSubject");
                target.RelationshipIds.Add("DocumentationSubjectId", row.DocumentationSubject.Id);
            }

            if (row.DocumentationValueType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationValueType, row.DocumentationValueType.Id, index26, "DocumentationFact.DocumentationValueType");
                target.RelationshipIds.Add("DocumentationValueTypeId", row.DocumentationValueType.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationFact").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationFactType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ImportedAt is not null)
                target.Values.Add("ImportedAt", row.ImportedAt);
            if (row.ImporterId is not null)
                target.Values.Add("ImporterId", row.ImporterId);
            if (row.ImporterVersion is not null)
                target.Values.Add("ImporterVersion", row.ImporterVersion);
            if (row.SourceFingerprint is not null)
                target.Values.Add("SourceFingerprint", row.SourceFingerprint);
            if (row.Status is not null)
                target.Values.Add("Status", row.Status);
            if (row.DocumentationSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSource, row.DocumentationSource.Id, index14, "DocumentationImportBatch.DocumentationSource");
                target.RelationshipIds.Add("DocumentationSourceId", row.DocumentationSource.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationImportBatch").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IncludeInstances is not null)
                target.Values.Add("IncludeInstances", row.IncludeInstances);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.SafetyStatus is not null)
                target.Values.Add("SafetyStatus", row.SafetyStatus);
            if (row.DocumentationSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSource, row.DocumentationSource.Id, index14, "DocumentationInstanceImportSpec.DocumentationSource");
                target.RelationshipIds.Add("DocumentationSourceId", row.DocumentationSource.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationInstanceImportSpec").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.DocumentationLayoutType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationLayoutType, row.DocumentationLayoutType.Id, index8, "DocumentationLayout.DocumentationLayoutType");
                target.RelationshipIds.Add("DocumentationLayoutTypeId", row.DocumentationLayoutType.Id);
            }

            if (row.DocumentationTheme is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationTheme, row.DocumentationTheme.Id, index23, "DocumentationLayout.DocumentationTheme");
                target.RelationshipIds.Add("DocumentationThemeId", row.DocumentationTheme.Id);
            }

            if (row.PreviousLayout is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousLayout, row.PreviousLayout.Id, index7, "DocumentationLayout.PreviousLayout");
                target.RelationshipIds.Add("PreviousLayoutId", row.PreviousLayout.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationLayout").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationLayoutType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Body is not null)
                target.Values.Add("Body", row.Body);
            if (row.LastReviewedImportBatchId is not null)
                target.Values.Add("LastReviewedImportBatchId", row.LastReviewedImportBatchId);
            if (row.Origin is not null)
                target.Values.Add("Origin", row.Origin);
            if (row.ReviewStatus is not null)
                target.Values.Add("ReviewStatus", row.ReviewStatus);
            if (row.Slot is not null)
                target.Values.Add("Slot", row.Slot);
            if (row.Title is not null)
                target.Values.Add("Title", row.Title);
            if (row.DocumentationSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSubject, row.DocumentationSubject.Id, index16, "DocumentationNarrative.DocumentationSubject");
                target.RelationshipIds.Add("DocumentationSubjectId", row.DocumentationSubject.Id);
            }

            if (row.PreviousNarrative is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousNarrative, row.PreviousNarrative.Id, index9, "DocumentationNarrative.PreviousNarrative");
                target.RelationshipIds.Add("PreviousNarrativeId", row.PreviousNarrative.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationNarrative").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Include is not null)
                target.Values.Add("Include", row.Include);
            if (row.PropertyName is not null)
                target.Values.Add("PropertyName", row.PropertyName);
            if (row.ReviewStatus is not null)
                target.Values.Add("ReviewStatus", row.ReviewStatus);
            if (row.DocumentationEntityImportSpec is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationEntityImportSpec, row.DocumentationEntityImportSpec.Id, index2, "DocumentationPropertyImportSpec.DocumentationEntityImportSpec");
                target.RelationshipIds.Add("DocumentationEntityImportSpecId", row.DocumentationEntityImportSpec.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationPropertyImportSpec").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DocumentationImportBatch is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationImportBatch, row.DocumentationImportBatch.Id, index5, "DocumentationRelationship.DocumentationImportBatch");
                target.RelationshipIds.Add("DocumentationImportBatchId", row.DocumentationImportBatch.Id);
            }

            if (row.DocumentationRelationshipType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationRelationshipType, row.DocumentationRelationshipType.Id, index13, "DocumentationRelationship.DocumentationRelationshipType");
                target.RelationshipIds.Add("DocumentationRelationshipTypeId", row.DocumentationRelationshipType.Id);
            }

            if (row.DocumentationSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSource, row.DocumentationSource.Id, index14, "DocumentationRelationship.DocumentationSource");
                target.RelationshipIds.Add("DocumentationSourceId", row.DocumentationSource.Id);
            }

            if (row.FromSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromSubject, row.FromSubject.Id, index16, "DocumentationRelationship.FromSubject");
                target.RelationshipIds.Add("FromSubjectId", row.FromSubject.Id);
            }

            if (row.PreviousRelationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousRelationship, row.PreviousRelationship.Id, index11, "DocumentationRelationship.PreviousRelationship");
                target.RelationshipIds.Add("PreviousRelationshipId", row.PreviousRelationship.Id);
            }

            if (row.ToSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ToSubject, row.ToSubject.Id, index16, "DocumentationRelationship.ToSubject");
                target.RelationshipIds.Add("ToSubjectId", row.ToSubject.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Include is not null)
                target.Values.Add("Include", row.Include);
            if (row.RelationshipSelector is not null)
                target.Values.Add("RelationshipSelector", row.RelationshipSelector);
            if (row.ReviewStatus is not null)
                target.Values.Add("ReviewStatus", row.ReviewStatus);
            if (row.DocumentationEntityImportSpec is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationEntityImportSpec, row.DocumentationEntityImportSpec.Id, index2, "DocumentationRelationshipImportSpec.DocumentationEntityImportSpec");
                target.RelationshipIds.Add("DocumentationEntityImportSpecId", row.DocumentationEntityImportSpec.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationRelationshipImportSpec").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationRelationshipType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DisplayName is not null)
                target.Values.Add("DisplayName", row.DisplayName);
            if (row.ImportedAt is not null)
                target.Values.Add("ImportedAt", row.ImportedAt);
            if (row.ImporterId is not null)
                target.Values.Add("ImporterId", row.ImporterId);
            if (row.Locator is not null)
                target.Values.Add("Locator", row.Locator);
            if (row.SourceFingerprint is not null)
                target.Values.Add("SourceFingerprint", row.SourceFingerprint);
            if (row.Status is not null)
                target.Values.Add("Status", row.Status);
            if (row.DocumentationSourceType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSourceType, row.DocumentationSourceType.Id, index15, "DocumentationSource.DocumentationSourceType");
                target.RelationshipIds.Add("DocumentationSourceTypeId", row.DocumentationSourceType.Id);
            }

            if (row.DocumentationWorkspace is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationWorkspace, row.DocumentationWorkspace.Id, index30, "DocumentationSource.DocumentationWorkspace");
                target.RelationshipIds.Add("DocumentationWorkspaceId", row.DocumentationWorkspace.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationSourceType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DisplayName is not null)
                target.Values.Add("DisplayName", row.DisplayName);
            if (row.DisplayPath is not null)
                target.Values.Add("DisplayPath", row.DisplayPath);
            if (row.NativeId is not null)
                target.Values.Add("NativeId", row.NativeId);
            if (row.SourceTypeName is not null)
                target.Values.Add("SourceTypeName", row.SourceTypeName);
            if (row.Status is not null)
                target.Values.Add("Status", row.Status);
            if (row.Summary is not null)
                target.Values.Add("Summary", row.Summary);
            if (row.DocumentationSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSource, row.DocumentationSource.Id, index14, "DocumentationSubject.DocumentationSource");
                target.RelationshipIds.Add("DocumentationSourceId", row.DocumentationSource.Id);
            }

            if (row.DocumentationSubjectType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSubjectType, row.DocumentationSubjectType.Id, index18, "DocumentationSubject.DocumentationSubjectType");
                target.RelationshipIds.Add("DocumentationSubjectTypeId", row.DocumentationSubjectType.Id);
            }

            if (row.ParentSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParentSubject, row.ParentSubject.Id, index16, "DocumentationSubject.ParentSubject");
                target.RelationshipIds.Add("ParentSubjectId", row.ParentSubject.Id);
            }

            if (row.PreviousSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousSubject, row.PreviousSubject.Id, index16, "DocumentationSubject.PreviousSubject");
                target.RelationshipIds.Add("PreviousSubjectId", row.PreviousSubject.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationSubject").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Alias is not null)
                target.Values.Add("Alias", row.Alias);
            if (row.Reason is not null)
                target.Values.Add("Reason", row.Reason);
            if (row.DocumentationSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSubject, row.DocumentationSubject.Id, index16, "DocumentationSubjectAlias.DocumentationSubject");
                target.RelationshipIds.Add("DocumentationSubjectId", row.DocumentationSubject.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationSubjectAlias").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationSubjectType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Html is not null)
                target.Values.Add("Html", row.Html);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.SourceUrl is not null)
                target.Values.Add("SourceUrl", row.SourceUrl);
            if (row.DocumentationTemplateType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationTemplateType, row.DocumentationTemplateType.Id, index22, "DocumentationTemplate.DocumentationTemplateType");
                target.RelationshipIds.Add("DocumentationTemplateTypeId", row.DocumentationTemplateType.Id);
            }

            if (row.DocumentationTheme is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationTheme, row.DocumentationTheme.Id, index23, "DocumentationTemplate.DocumentationTheme");
                target.RelationshipIds.Add("DocumentationThemeId", row.DocumentationTheme.Id);
            }

            if (row.PreviousTemplate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousTemplate, row.PreviousTemplate.Id, index19, "DocumentationTemplate.PreviousTemplate");
                target.RelationshipIds.Add("PreviousTemplateId", row.PreviousTemplate.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationTemplate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.DocumentationTemplate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationTemplate, row.DocumentationTemplate.Id, index19, "DocumentationTemplateRegion.DocumentationTemplate");
                target.RelationshipIds.Add("DocumentationTemplateId", row.DocumentationTemplate.Id);
            }

            if (row.DocumentationTemplateRegionType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationTemplateRegionType, row.DocumentationTemplateRegionType.Id, index21, "DocumentationTemplateRegion.DocumentationTemplateRegionType");
                target.RelationshipIds.Add("DocumentationTemplateRegionTypeId", row.DocumentationTemplateRegionType.Id);
            }

            if (row.PreviousRegion is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousRegion, row.PreviousRegion.Id, index20, "DocumentationTemplateRegion.PreviousRegion");
                target.RelationshipIds.Add("PreviousRegionId", row.PreviousRegion.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationTemplateRegion").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationTemplateRegionType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationTemplateType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.RenderOptions is not null)
                target.Values.Add("RenderOptions", row.RenderOptions);
            if (row.Version is not null)
                target.Values.Add("Version", row.Version);
            instance.GetOrCreateEntityRecords("DocumentationTheme").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Content is not null)
                target.Values.Add("Content", row.Content);
            if (row.Hash is not null)
                target.Values.Add("Hash", row.Hash);
            if (row.Href is not null)
                target.Values.Add("Href", row.Href);
            if (row.MediaType is not null)
                target.Values.Add("MediaType", row.MediaType);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.DocumentationThemeAssetType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationThemeAssetType, row.DocumentationThemeAssetType.Id, index25, "DocumentationThemeAsset.DocumentationThemeAssetType");
                target.RelationshipIds.Add("DocumentationThemeAssetTypeId", row.DocumentationThemeAssetType.Id);
            }

            if (row.DocumentationTheme is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationTheme, row.DocumentationTheme.Id, index23, "DocumentationThemeAsset.DocumentationTheme");
                target.RelationshipIds.Add("DocumentationThemeId", row.DocumentationTheme.Id);
            }

            if (row.PreviousAsset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousAsset, row.PreviousAsset.Id, index24, "DocumentationThemeAsset.PreviousAsset");
                target.RelationshipIds.Add("PreviousAssetId", row.PreviousAsset.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationThemeAsset").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationThemeAssetType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationValueType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Summary is not null)
                target.Values.Add("Summary", row.Summary);
            if (row.Title is not null)
                target.Values.Add("Title", row.Title);
            if (row.DocumentationViewType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationViewType, row.DocumentationViewType.Id, index29, "DocumentationView.DocumentationViewType");
                target.RelationshipIds.Add("DocumentationViewTypeId", row.DocumentationViewType.Id);
            }

            if (row.RootSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RootSubject, row.RootSubject.Id, index16, "DocumentationView.RootSubject");
                target.RelationshipIds.Add("RootSubjectId", row.RootSubject.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationView").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ParentNodeId is not null)
                target.Values.Add("ParentNodeId", row.ParentNodeId);
            if (row.Selection is not null)
                target.Values.Add("Selection", row.Selection);
            if (row.Title is not null)
                target.Values.Add("Title", row.Title);
            if (row.DocumentationSubject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationSubject, row.DocumentationSubject.Id, index16, "DocumentationViewNode.DocumentationSubject");
                target.RelationshipIds.Add("DocumentationSubjectId", row.DocumentationSubject.Id);
            }

            if (row.DocumentationView is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationView, row.DocumentationView.Id, index27, "DocumentationViewNode.DocumentationView");
                target.RelationshipIds.Add("DocumentationViewId", row.DocumentationView.Id);
            }

            if (row.PreviousNode is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousNode, row.PreviousNode.Id, index28, "DocumentationViewNode.PreviousNode");
                target.RelationshipIds.Add("PreviousNodeId", row.PreviousNode.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationViewNode").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationViewType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Summary is not null)
                target.Values.Add("Summary", row.Summary);
            if (row.DocumentationWorkspaceType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DocumentationWorkspaceType, row.DocumentationWorkspaceType.Id, index31, "DocumentationWorkspace.DocumentationWorkspaceType");
                target.RelationshipIds.Add("DocumentationWorkspaceTypeId", row.DocumentationWorkspaceType.Id);
            }

            instance.GetOrCreateEntityRecords("DocumentationWorkspace").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DocumentationWorkspaceType").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}