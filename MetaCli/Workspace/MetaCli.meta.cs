#nullable enable
using System;
using System.Collections.Generic;

namespace MetaCli;

public sealed partial class AllowedValue
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Value { get; set; } = null!;
    public ValueShape ValueShape { get; set; } = null!;
}

public sealed partial class Application
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? ExecutableName { get; set; }
    public string Name { get; set; } = null!;
    public string? Version { get; set; }
}

public sealed partial class ApplicationDefaultCommand
{
    public string Id { get; set; } = null!;
    public Application Application { get; set; } = null!;
    public ExecutableCommand ExecutableCommand { get; set; } = null!;
}

public sealed partial class ApplicationParameter
{
    public string Id { get; set; } = null!;
    public Application Application { get; set; } = null!;
    public Parameter Parameter { get; set; } = null!;
}

public sealed partial class Command
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? Token { get; set; }
    public Application Application { get; set; } = null!;
    public Command? ParentCommand { get; set; }
}

public sealed partial class ExecutableCommand
{
    public string Id { get; set; } = null!;
    public Command Command { get; set; } = null!;
}

public sealed partial class ExecutableCommandParameter
{
    public string Id { get; set; } = null!;
    public ExecutableCommand ExecutableCommand { get; set; } = null!;
    public Parameter Parameter { get; set; } = null!;
}

public sealed partial class Option
{
    public string Id { get; set; } = null!;
    public Parameter Parameter { get; set; } = null!;
}

public sealed partial class OptionToken
{
    public string Id { get; set; } = null!;
    public string Token { get; set; } = null!;
    public Option Option { get; set; } = null!;
    public OptionToken? PreviousToken { get; set; }
}

public sealed partial class Parameter
{
    public string Id { get; set; } = null!;
    public string? DefaultValue { get; set; }
    public string? Description { get; set; }
    public string? IsRepeatable { get; set; }
    public string? IsRequired { get; set; }
    public string Name { get; set; } = null!;
    public ValueShape ValueShape { get; set; } = null!;
}

public sealed partial class ParameterGroup
{
    public string Id { get; set; } = null!;
    public string? AllowsMultiple { get; set; }
    public string? Description { get; set; }
    public string? IsRequired { get; set; }
    public string Name { get; set; } = null!;
    public ExecutableCommand ExecutableCommand { get; set; } = null!;
}

public sealed partial class ParameterGroupMember
{
    public string Id { get; set; } = null!;
    public ParameterGroup ParameterGroup { get; set; } = null!;
    public Parameter Parameter { get; set; } = null!;
    public ParameterGroupMember? PreviousMember { get; set; }
}

public sealed partial class PositionalArgument
{
    public string Id { get; set; } = null!;
    public Parameter Parameter { get; set; } = null!;
    public PositionalArgument? PreviousArgument { get; set; }
}

public sealed partial class ValueArity
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? MaxValueCount { get; set; }
    public string MinValueCount { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class ValueShape
{
    public string Id { get; set; } = null!;
    public string? AllowsOptionLikeValue { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? ValueLabel { get; set; }
    public ValueArity ValueArity { get; set; } = null!;
}

public sealed partial class MetaCliModel
{
    public static MetaCliModel CreateEmpty() => new();

    public List<AllowedValue> AllowedValueList { get; set; } = new();
    public RecordCollection<AllowedValue> AllowedValues => new(this, static model => model.AllowedValueList, static record => record.Id);

    public List<Application> ApplicationList { get; set; } = new();
    public RecordCollection<Application> Applications => new(this, static model => model.ApplicationList, static record => record.Id);

    public List<ApplicationDefaultCommand> ApplicationDefaultCommandList { get; set; } = new();
    public RecordCollection<ApplicationDefaultCommand> ApplicationDefaultCommands => new(this, static model => model.ApplicationDefaultCommandList, static record => record.Id);

    public List<ApplicationParameter> ApplicationParameterList { get; set; } = new();
    public RecordCollection<ApplicationParameter> ApplicationParameters => new(this, static model => model.ApplicationParameterList, static record => record.Id);

    public List<Command> CommandList { get; set; } = new();
    public RecordCollection<Command> Commands => new(this, static model => model.CommandList, static record => record.Id);

    public List<ExecutableCommand> ExecutableCommandList { get; set; } = new();
    public RecordCollection<ExecutableCommand> ExecutableCommands => new(this, static model => model.ExecutableCommandList, static record => record.Id);

    public List<ExecutableCommandParameter> ExecutableCommandParameterList { get; set; } = new();
    public RecordCollection<ExecutableCommandParameter> ExecutableCommandParameters => new(this, static model => model.ExecutableCommandParameterList, static record => record.Id);

    public List<Option> OptionList { get; set; } = new();
    public RecordCollection<Option> Options => new(this, static model => model.OptionList, static record => record.Id);

    public List<OptionToken> OptionTokenList { get; set; } = new();
    public RecordCollection<OptionToken> OptionTokens => new(this, static model => model.OptionTokenList, static record => record.Id);

    public List<Parameter> ParameterList { get; set; } = new();
    public RecordCollection<Parameter> Parameters => new(this, static model => model.ParameterList, static record => record.Id);

    public List<ParameterGroup> ParameterGroupList { get; set; } = new();
    public RecordCollection<ParameterGroup> ParameterGroups => new(this, static model => model.ParameterGroupList, static record => record.Id);

    public List<ParameterGroupMember> ParameterGroupMemberList { get; set; } = new();
    public RecordCollection<ParameterGroupMember> ParameterGroupMembers => new(this, static model => model.ParameterGroupMemberList, static record => record.Id);

    public List<PositionalArgument> PositionalArgumentList { get; set; } = new();
    public RecordCollection<PositionalArgument> PositionalArguments => new(this, static model => model.PositionalArgumentList, static record => record.Id);

    public List<ValueArity> ValueArityList { get; set; } = new();
    public RecordCollection<ValueArity> ValueAritys => new(this, static model => model.ValueArityList, static record => record.Id);

    public List<ValueShape> ValueShapeList { get; set; } = new();
    public RecordCollection<ValueShape> ValueShapes => new(this, static model => model.ValueShapeList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaCliModel model,
        global::System.Func<MetaCliModel, List<T>> getRecords,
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

public static partial class MetaCliInstance
{
    public static MetaCliModel Create()
    {
        var model = MetaCliModel.CreateEmpty();

        return model;
    }
}
