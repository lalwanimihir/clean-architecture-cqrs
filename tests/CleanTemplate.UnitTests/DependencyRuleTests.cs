using System.Reflection;

namespace CleanTemplate.UnitTests;

/// <summary>Fails when a layer starts to use something it must not know about.</summary>
public class DependencyRuleTests
{
    private static readonly Assembly Domain = typeof(Domain.DomainException).Assembly;
    private static readonly Assembly Application = typeof(Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(Infrastructure.DependencyInjection).Assembly;

    private static IEnumerable<string> References(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name!);

    [Test]
    public void Domain_uses_only_dotnet_itself() =>
        References(Domain).Should().OnlyContain(name =>
            // The coverage tool adds a reference to netstandard, which is part of .NET.
            name.StartsWith("System.") || name == "netstandard");

    [Test]
    public void Application_uses_no_other_layer_than_domain() =>
        References(Application).Where(name => name.StartsWith("CleanTemplate.")).Should().Equal("CleanTemplate.Domain");

    [Test]
    public void Application_knows_nothing_about_the_database_or_the_web() =>
        References(Application).Should().NotContain(name =>
            name.StartsWith("Microsoft.EntityFrameworkCore") || name.StartsWith("Microsoft.AspNetCore")
            || name.StartsWith("Microsoft.Data") || name.StartsWith("Serilog") || name.StartsWith("FastEndpoints"));

    [Test]
    public void Infrastructure_does_not_use_the_api() =>
        References(Infrastructure).Should().NotContain("CleanTemplate.Api").And.NotContain(name => name.StartsWith("Microsoft.AspNetCore"));
}
