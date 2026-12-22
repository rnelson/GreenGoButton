using System;
using System.IO;
using GgbCompiler;
using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GgbCompilerTests;

[TestClass]
public class SimpleCompilerTests
{
    private string _outputDirectory = string.Empty;

    [TestInitialize]
    public void Initialize()
    {
        if (string.IsNullOrWhiteSpace(_outputDirectory) || !Directory.Exists(_outputDirectory))
            _outputDirectory = Path.GetDirectoryName(typeof(SimpleCompilerTests).Assembly.Location) ?? Environment.GetFolderPath(Environment.SpecialFolder.Personal);

        var random = Path.GetRandomFileName();
        while (Directory.Exists(Path.Combine(_outputDirectory, random)))
            random = Path.GetRandomFileName();

        _outputDirectory = Path.Combine(_outputDirectory, random);
        Directory.CreateDirectory(_outputDirectory);
    }
        
    [TestMethod]
    public void TestSimpleAssemblyByCode()
    {
        const string code = """

                            using System;
                            namespace TestSimpleAssemblyByCode;
                            public class MyTestClass
                            {
                                public void Print(string message)
                                {
                                    Console.WriteLine(message);
                                }
                            }
                            """;

        var compiler = new Compiler();
        compiler.AddCode(code);
            
        compiler.Generate(
            OutputKind.DynamicallyLinkedLibrary,
            _outputDirectory,
            "TestSimpleAssemblyByCode.dll"
        );
    }
}