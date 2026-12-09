using System;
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

    private const string DatetimePlaceHolder = "{{datetime}}";
    private const string NamespacePlaceHolder = "{{namespace}}";
    private const string ClassPlaceHolder = "{{class}}";
    private const string GeneratedSourcePlaceHolder = 
        $$$"""
           /// <summary>
           /// Class generated on {{{DatetimePlaceHolder}}}
           /// </summary>
           
           namespace {{{NamespacePlaceHolder}}};

           public partial class {{{ClassPlaceHolder}}}
           {
           }
           """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(ctx =>
        ctx.AddSource(hintName: "ToJsonSerializerAttribute.g.cs", SourceText.From(ToJsonSerializer, Encoding.UTF8)));

        var provider = context.SyntaxProvider.CreateSyntaxProvider(
            Predicate,
            Transform);
        
        context.RegisterSourceOutput(provider, Generate);
    }

    private static void Generate(SourceProductionContext context, ClassInfo? classInfo)
    {
        if (classInfo is null)
        {
            return;
        }

        var sourceTxt = GeneratedSourcePlaceHolder
            .Replace(DatetimePlaceHolder, DateTime.Now.ToString("s"))
            .Replace(NamespacePlaceHolder, classInfo.Value.Namespace)
            .Replace(ClassPlaceHolder, classInfo.Value.Name);

        context.AddSource($"{classInfo.Value.Name}.g.cs", sourceTxt);
    }

    private static ClassInfo? Transform(GeneratorSyntaxContext syntaxContext, CancellationToken cancellationToken)
    {
        var classDeclarationSyntax = (ClassDeclarationSyntax)syntaxContext.Node;
        var attributeLists = classDeclarationSyntax.AttributeLists;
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
                
                var attributeSyntaxInfo = syntaxContext.SemanticModel.GetSymbolInfo(attributeSyntax, cancellationToken);
                if (attributeSyntaxInfo.Symbol is not IMethodSymbol methodSymbol)
                {
                    continue;
                }
                
                var attributeSymbol = methodSymbol.ContainingType;
                if (attributeSymbol.ToDisplayString() != "Demo.Generator.ToJsonSerializerAttribute"
                    && attributeSymbol.ToDisplayString() != "Demo.Generator.ToJsonSerializer")
                {
                    continue;
                }
                
                var classSymbol = syntaxContext.SemanticModel
                    .GetDeclaredSymbol(classDeclarationSyntax);

                var classInfo = new ClassInfo()
                {
                    Namespace = classSymbol?.ContainingNamespace.ToDisplayString(),
                    Name = classSymbol?.Name
                };

                return classInfo;
            }
        }
        return null;
    }
    private static bool Predicate(SyntaxNode node, CancellationToken cancellationToken)
    {
        return node is ClassDeclarationSyntax;
    }
}

public record struct ClassInfo
{
    public string? Namespace { get; set; }
    public string? Name { get; set; }
}
