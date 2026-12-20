using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FitnessBar.Core;
using Xunit;

namespace FitnessBar.Tests;

public class BarTextsTests
{
    private static string Script()
    {
        using var stream = typeof(BarTextsTests).Assembly.GetManifestResourceStream("FitnessBar.fitnessbar.js")!;
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }

    [Fact]
    public void Every_word_the_script_reads_is_sent()
    {
        var sent = BarTexts.Words.Named.Select(line => line.Name).ToHashSet();
        var read = Regex.Matches(Script(), @"word\('([a-z]+)'\)").Select(match => match.Groups[1].Value).Distinct().ToArray();

        Assert.NotEmpty(read);
        Assert.All(read, name => Assert.Contains(name, sent));
        Assert.All(sent, name => Assert.Contains(name, read));
    }

    /// <summary>Every line a player reads lives in BarTexts, where a translation can reach it.</summary>
    [Fact]
    public void The_script_keeps_no_Chinese()
    {
        Assert.DoesNotMatch(@"[\u3000-\u9fff\uff00-\uffef]", Script());
    }
}
