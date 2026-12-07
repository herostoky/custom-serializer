namespace Demo.Generator;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Text;

[Generator]
public class ToJsonGenerator : IIncrementalGenerator
{
    private const string HelloWorld = """
        namespace Demo.Generator;

        public class HelloWorld
        {
        }
        """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(ctx =>
        ctx.AddSource(hintName: "HelloWorld.g.cs", SourceText.From(HelloWorld, Encoding.UTF8)));
    }
}
