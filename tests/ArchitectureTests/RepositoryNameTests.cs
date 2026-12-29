using System.Text.RegularExpressions;
using Xunit;

namespace ArchitectureTests;

public sealed partial class RepositoryNameTests
{
    // I160.1
    [Theory]
    [InlineData("containers/claude/compose.yaml", 5)]
    [InlineData("scripts/Enable-SpecApprovedCheck.ps1", 1)]
    [InlineData("scripts/Set-ClaudeIdentity.ps1", 1)]
    [InlineData("scripts/Set-GitHubGuardrails.ps1", 1)]
    public void WorkersAndScripts_ByDefault_UseThisRepository(string file, int defaults)
    {
        string text = File.ReadAllText(Path.Combine(Repo.Root, file));

        string[] names = [.. DefaultRepository().Matches(text).Select(match => match.Groups["name"].Value)];

        Assert.Equal(Enumerable.Repeat("calumrees99/ai-software-factory", defaults), names);
    }

    [GeneratedRegex(@"(REPOSITORY:-|\$Repository = ')(?<name>[^}']+)", RegexOptions.ExplicitCapture)]
    private static partial Regex DefaultRepository();
}
