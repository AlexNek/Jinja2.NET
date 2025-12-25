using Jinja2.NET.Interfaces;

namespace Jinja2.NET.Nodes;

public class FunctionCallNode : ExpressionNode
{
    public string FunctionName { get; }
    public List<ExpressionNode> Arguments { get; }
    public Dictionary<string, ExpressionNode> Kwargs { get; }

    public FunctionCallNode(string functionName, List<ExpressionNode> arguments, Dictionary<string, ExpressionNode>? kwargs = null)
    {
        FunctionName = functionName ?? throw new ArgumentNullException(nameof(functionName));
        Arguments = arguments ?? new List<ExpressionNode>();
        Kwargs = kwargs ?? new Dictionary<string, ExpressionNode>();
    }

    public override object? Accept(INodeVisitor visitor)
    {
        return visitor.Visit(this);
    }

    public override string ToString()
    {
        var args = Arguments.Select(arg => arg.ToString()).ToList();
        if (Kwargs.Count > 0)
        {
            args.AddRange(Kwargs.Select(kv => $"{kv.Key}={kv.Value}"));
        }
        var argsStr = args.Count > 0 ? string.Join(", ", args) : "";
        return $"FunctionCallNode: {FunctionName}({argsStr})";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not FunctionCallNode other) return false;
        return FunctionName == other.FunctionName &&
               Arguments.SequenceEqual(other.Arguments) &&
               Kwargs.Count == other.Kwargs.Count &&
               Kwargs.All(k => other.Kwargs.ContainsKey(k.Key) && Equals(other.Kwargs[k.Key], k.Value));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(FunctionName, Arguments.Count, Kwargs.Count);
    }
}