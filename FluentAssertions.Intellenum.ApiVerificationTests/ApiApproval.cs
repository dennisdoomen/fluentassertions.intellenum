using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.XPath;
using Pathy;
using PublicApiGenerator;
using VerifyTests;
using VerifyTests.DiffPlex;
using VerifyXunit;
using Xunit;

namespace FluentAssertions.Intellenum.ApiVerificationTests;

public class ApiApproval
{
    private static readonly ChainablePath SourcePath = ChainablePath.Current / ".." / ".." / ".." / "..";

    static ApiApproval()
    {
        VerifyDiffPlex.Initialize(OutputType.Minimal);
    }

    [Theory]
    [ClassData(typeof(TargetFrameworksTheoryData))]
    public Task ApproveApi(string framework)
    {
        var configuration = typeof(ApiApproval).Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()!.Configuration;
        var assemblyFile = SourcePath / "FluentAssertions.Intellenum" / "bin" / configuration / framework / "FluentAssertions.Intellenum.dll";
        var assembly = Assembly.LoadFile(assemblyFile);
        var publicApi = assembly.GeneratePublicApi(options: null);

        return Verifier
            .Verify(publicApi)
            .ScrubLinesContaining(StringComparison.Ordinal, "FrameworkDisplayName")
            .UseDirectory("ApprovedApi")
            .UseFileName(framework)
            .DisableDiff();
    }

    [SuppressMessage("Performance", "CA1812", Justification = "Instantiated by xUnit through ClassData")]
    private sealed class TargetFrameworksTheoryData : TheoryData<string>
    {
        public TargetFrameworksTheoryData()
        {
            var csproj = SourcePath / "FluentAssertions.Intellenum" / "FluentAssertions.Intellenum.csproj";
            var project = XDocument.Load(csproj);
            var targetFrameworks = project.XPathSelectElement("/Project/PropertyGroup/TargetFrameworks")
                ?? project.XPathSelectElement("/Project/PropertyGroup/TargetFramework");
            AddRange(targetFrameworks!.Value.Split(';'));
        }
    }
}
