using Meta.Operations.Domain;
using Meta.Operations;
using Meta.Surfaces.CSharp;
using Meta.Surfaces.Sql;
using Meta.Surfaces.Xml;

namespace Meta.Core.Tests;

public sealed class MetaIdentityTests
{
    [Fact]
    public void Identity_RequiresExactSpelling()
    {
        const string authored = "Customer-North";

        var accepted = MetaIdentity.Require(authored, "Record Id.");

        Assert.Equal(authored, accepted);
        Assert.False(MetaIdentity.Comparer.Equals(authored, "customer-north"));
    }

    [Fact]
    public void Identity_RejectsPaddingAndAcceptsLongRecordIds()
    {
        Assert.True(MetaIdentity.IsValid(new string('x', 4096)));
        Assert.False(MetaIdentity.IsValid(" padded"));
        Assert.False(MetaIdentity.IsValid("padded "));
    }

    [Fact]
    public void Identity_AcceptsUnicodeAndRejectsControlsAndMalformedText()
    {
        for (var character = ' '; character <= '~'; character++)
        {
            Assert.True(
                MetaIdentity.IsValid($"A{character}Z"),
                $"Printable ASCII character {(int)character} should be accepted.");
        }

        Assert.False(MetaIdentity.IsValid("tab\tcharacter"));
        Assert.False(MetaIdentity.IsValid("x\u007fy"));
        Assert.False(MetaIdentity.IsValid("x\ud800y"));
        Assert.False(MetaIdentity.IsValid("x\udc00y"));
        Assert.False(MetaIdentity.IsValid("x\ufffey"));
        Assert.False(MetaIdentity.IsValid("x\uffffy"));
        Assert.True(MetaIdentity.IsValid("greek-\u03c3"));
        Assert.True(MetaIdentity.IsValid("sharp-\u00df"));
        Assert.True(MetaIdentity.IsValid("plane-\U00010428"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FileWorkspaces_PreserveDistinctUnicodeIdsAndTheirRelationships(bool csharp)
    {
        var prefix = new string('x', 450);
        var composed = prefix + "M\u00e5nad";
        var decomposed = prefix + "Ma\u030anad";
        var state = WorkspaceTestData.BuildState();
        var records = state.Instance.GetOrCreateEntityRecords("Node");
        records[0].Id = composed;
        records[1].Id = decomposed;
        records[1].RelationshipIds["ParentId"] = composed;
        var directory = Directory.CreateTempSubdirectory("meta-unicode-identity-");
        try
        {
            if (csharp)
            {
                await CSharpWorkspace.CreateAsync(state, directory.FullName);
            }
            else
            {
                await XmlWorkspaceWriter.WriteNewAsync(state, directory.FullName);
            }

            await using IMetaWorkspace source = csharp
                ? await CSharpWorkspace.OpenAsync(directory.FullName)
                : await XmlWorkspaceReader.OpenAsync(directory.FullName);
            Assert.Null(await source.ReadRecordAsync("Node", prefix + "M\u00c5NAD"));
            var parent = await source.ReadRecordAsync("Node", composed);
            var child = await source.ReadRecordAsync("Node", decomposed);
            Assert.Equal(composed, parent?.Id);
            Assert.Equal(decomposed, child?.Id);
            Assert.Equal(composed, child!.RelationshipIds["ParentId"]);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void Name_EnforcesTheOneHundredTwentyEightCharacterBoundary()
    {
        Assert.Equal(128, MetaName.MaximumLength);
        Assert.True(MetaName.IsValid("MixedCase_1"));
        Assert.True(MetaName.IsValid(new string('x', MetaName.MaximumLength)));
        Assert.False(MetaName.IsValid(new string('x', MetaName.MaximumLength + 1)));
        Assert.False(MetaName.IsValid("not-a-name"));
        Assert.True(MetaName.Comparer.Equals("MixedCase", "mixedcase"));
    }

    [Fact]
    public void SqlConstraintNames_StayWithinTheSharedNameBoundary()
    {
        var entity = new string('E', MetaName.MaximumLength);
        var relationship = new string('R', MetaName.MaximumLength);

        var primaryKey = SqlWorkspaceNames.PrimaryKey(entity);
        var foreignKey = SqlWorkspaceNames.ForeignKey(
            entity,
            entity,
            relationship);

        Assert.True(primaryKey.Length <= MetaName.MaximumLength);
        Assert.True(foreignKey.Length <= MetaName.MaximumLength);
        Assert.Equal(primaryKey, SqlWorkspaceNames.PrimaryKey(entity));
        Assert.Equal(
            foreignKey,
            SqlWorkspaceNames.ForeignKey(entity, entity, relationship));
    }

    [Fact]
    public void SqlScriptWriter_EnforcesThePhysicalKeyContract()
    {
        var model = BuildModel();
        var instance = new GenericInstance { ModelName = model.Name };
        var record = new GenericRecord { Id = new string('x', 450) };
        instance.GetOrCreateEntityRecords("Item").Add(record);
        var state = new InMemoryWorkspace(model, instance);
        Assert.Contains(record.Id, MetaSqlWriter.Write(state).Data);
        record.Id += "y";
        Assert.Contains("450", Assert.Throws<InvalidOperationException>(() => MetaSqlWriter.Write(state)).Message);
        record.Id = "M\u00e5nad";
        Assert.Contains(record.Id, MetaSqlWriter.Write(state).Data);

        var optional = WorkspaceTestData.BuildState();
        optional.Instance.GetOrCreateEntityRecords("Node")[1].RelationshipIds["ParentId"] = string.Empty;
        Assert.DoesNotContain("UPDATE ", MetaSqlWriter.Write(optional).Data, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validation_AcceptsCaseDistinctIdsAndRejectsAnExactDuplicate()
    {
        var model = BuildModel();
        var workspace = new InMemoryWorkspace(
            model,
            new GenericInstance
            {
                ModelName = model.Name,
            });
        workspace.Instance.GetOrCreateEntityRecords("Item").Add(new GenericRecord { Id = "MixedCase" });
        workspace.Instance.GetOrCreateEntityRecords("Item").Add(new GenericRecord { Id = "mixedcase" });

        var diagnostics = WorkspaceValidator.Validate(
            workspace.Model,
            workspace.Instance);

        Assert.False(diagnostics.HasErrors);
        workspace.Instance.GetOrCreateEntityRecords("Item").Add(new GenericRecord { Id = "mixedcase" });
        Assert.Contains(WorkspaceValidator.Validate(workspace.Model, workspace.Instance).Issues,
            issue => issue.Code == "instance.id.duplicate");
    }

    [Fact]
    public void Validation_RejectsMemberNameMatchingItsEntity()
    {
        var propertyModel = BuildModel();
        propertyModel.FindEntity("Item")!.Properties.Add(
            new GenericProperty
            {
                Name = "item",
            });
        var propertyDiagnostics = WorkspaceValidator.Validate(
            propertyModel,
            new GenericInstance
            {
                ModelName = propertyModel.Name,
            });

        var relationshipModel = BuildModel();
        relationshipModel.FindEntity("Item")!.Relationships.Add(
            new GenericRelationship
            {
                Entity = "Item",
                IsNullable = true,
            });
        var relationshipDiagnostics = WorkspaceValidator.Validate(
            relationshipModel,
            new GenericInstance
            {
                ModelName = relationshipModel.Name,
            });

        Assert.Contains(
            propertyDiagnostics.Issues,
            issue => issue.Code == "entity.member.matches-entity");
        Assert.Contains(
            relationshipDiagnostics.Issues,
            issue => issue.Code == "entity.member.matches-entity");
    }

    [Fact]
    public void Validation_RejectsPropertyAndRelationshipNavigationCollision()
    {
        var model = BuildModel();
        var entity = model.FindEntity("Item")!;
        entity.Properties.Add(new GenericProperty
        {
            Name = "Parent",
        });
        entity.Relationships.Add(new GenericRelationship
        {
            Entity = "Item",
            Role = "Parent",
            IsNullable = true,
        });

        var diagnostics = WorkspaceValidator.Validate(
            model,
            new GenericInstance
            {
                ModelName = model.Name,
            });

        Assert.Contains(
            diagnostics.Issues,
            issue => issue.Code == "entity.member.collision");
    }

    private static GenericModel BuildModel()
    {
        var model = new GenericModel
        {
            Name = "IdentityModel",
        };
        model.Entities.Add(new GenericEntity { Name = "Item" });
        return model;
    }
}
