namespace Demo.Generator;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Text;

[Generator]
public class ToJsonGenerator : IIncrementalGenerator
{
    private const string ToJsonSerializer = """
        using System;
        
        namespace Demo.Generator;
        
        [AttributeUsage(AttributeTargets.Class)]
        public class ToJsonSerializerAttribute: Attribute;
        """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(ctx =>
        ctx.AddSource(hintName: "ToJsonSerializerAttribute.g.cs", SourceText.From(ToJsonSerializer, Encoding.UTF8)));
    }
}
