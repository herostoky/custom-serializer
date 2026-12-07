using System.Threading;
using Microsoft.CodeAnalysis.CSharp.Syntax;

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

        var provider = context.SyntaxProvider.CreateSyntaxProvider(
            Predicate,
            Transform);
    }

    private static ClassInfo? Transform(GeneratorSyntaxContext syntaxContext, CancellationToken cancellationToken)
    {
        var attributeLists = ((ClassDeclarationSyntax)syntaxContext.Node).AttributeLists;
        foreach (var attributeList in attributeLists)
        {
            foreach (var attributeSyntax in attributeList.Attributes)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return null;
                }
                
                var attributeName = attributeSyntax.Name.ToString();
                if(attributeName != "ToJsonSerializerAttribute"
                   && attributeName != "ToJsonSerializer")
                {
                    continue;
                }
                
                
            }
        }
        return new ClassInfo();
    }
    private static bool Predicate(SyntaxNode node, CancellationToken cancellationToken)
    {
        return node is ClassDeclarationSyntax { AttributeLists.Count: > 0 };
    }
}

public record struct ClassInfo
{
}
