using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace GgbCompiler;

public sealed class Compiler : ICompiler
{
    private static string RuntimeDirectory { get; }

    private readonly List<SyntaxTree> _trees;
    private readonly List<PortableExecutableReference> _references;

    static Compiler()
    {
        var mscorlib = typeof(object).GetTypeInfo().Assembly;
        var runtimeDirectory = Path.GetDirectoryName(mscorlib.Location);

        RuntimeDirectory = runtimeDirectory ?? throw new InvalidOperationException("unable to locate .NET runtime");
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Compiler"/> class.
    /// </summary>
    public Compiler()
    {
        _trees = [];
        _references = [];
    }

    /// <inheritdoc />
    public void AddCode(string code)
    {
        if (string.IsNullOrEmpty(code))
            throw new ArgumentException($"invalid {nameof(code)} provided", nameof(code));
        
        var tree = CSharpSyntaxTree.ParseText(code);
        _trees.Add(tree);
    }

    /// <inheritdoc />
    public void AddFile(string filename)
    {
        if (!File.Exists(filename))
            throw new ArgumentException($"file <{filename}> does not exist", nameof(filename));

        var code = File.ReadAllText(filename);
        AddCode(code);
    }

    /// <inheritdoc />
    public void AddReference(string filename)
    {
        if (!File.Exists(filename))
            throw new ArgumentException($"assembly <{filename}> does not exist", nameof(filename));
        
        _references.Add(MetadataReference.CreateFromFile(filename));
    }

    /// <inheritdoc />
    public void Generate(OutputKind outputKind, string destination, string baseName)
    {
        AddDefaultReferences();

        string extension;
        switch (outputKind)
        {
            case OutputKind.ConsoleApplication:
            case OutputKind.WindowsApplication:
            case OutputKind.WindowsRuntimeApplication:
                extension = "exe";
                break;
            case OutputKind.DynamicallyLinkedLibrary:
            case OutputKind.NetModule:
                extension = "dll";
                break;
            case OutputKind.WindowsRuntimeMetadata:
            default:
                throw new ArgumentOutOfRangeException(nameof(outputKind), outputKind, null);
        }

        var filename = $"{baseName}.{extension}";
        var pdb = $"{baseName}.pdb";
        var runtime = $"{baseName}.runtimeconfig.json";

        var compilation = CSharpCompilation.Create(
            baseName,
            _trees,
            _references,
            new(outputKind)
        );
        _ = compilation.Emit(Path.Combine(destination, filename), Path.Combine(destination, pdb));
        File.WriteAllText(Path.Combine(destination, runtime), GenerateRuntimeConfig());
    }

    private void AddDefaultReferences()
    {
        var sysRuntime = Path.Combine(RuntimeDirectory, "System.Runtime.dll");
        
        _references.Add(MetadataReference.CreateFromFile(typeof(object).Assembly.Location));
        _references.Add(MetadataReference.CreateFromFile(typeof(Console).Assembly.Location));
        _references.Add(MetadataReference.CreateFromFile(sysRuntime));
    }

    private static string GenerateRuntimeConfig()
    {
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream, new() { Indented = true });

        writer.WriteStartObject();
        writer.WriteStartObject("runtimeOptions");
        writer.WriteStartObject("framework");
        writer.WriteString("name", "Microsoft.NETCore.App");
        writer.WriteString("version", RuntimeInformation.FrameworkDescription.Replace(".NET ", string.Empty));
        writer.WriteEndObject();
        writer.WriteEndObject();
        writer.WriteEndObject();
        writer.Flush();

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}