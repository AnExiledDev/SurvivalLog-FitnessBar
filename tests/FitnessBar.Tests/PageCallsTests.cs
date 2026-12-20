using ExiledToolkit.Web;
using FitnessBar.Core;
using Xunit;

namespace FitnessBar.Tests;

public class PageCallsTests
{
    [Fact]
    public void The_install_call_carries_the_whole_script()
    {
        const string script = "(function(){window.__slfitness={apply:function(){return \"ok\";}};})();\n// last line";

        Assert.Contains(JsText.Literal(script), PageCalls.Install(script, new Fitness(72, 100), ""));
    }

    [Fact]
    public void Every_call_hands_the_page_the_reading()
    {
        var fitness = new Fitness(72, 100);
        const string expected = "{value:72,max:100}";

        Assert.Equal(expected, PageCalls.Reading(fitness));
        Assert.Contains(expected, PageCalls.Check(fitness, ""));
        Assert.Contains(expected, PageCalls.Install("", fitness, ""));
    }

    /// <summary>The words go in after the script is known to be there and before apply draws with them.</summary>
    [Fact]
    public void The_words_go_in_before_the_reading_is_applied()
    {
        const string words = "w.__slfitnessWords={};";

        foreach (var call in new[] { PageCalls.Check(new Fitness(72, 100), words), PageCalls.Install("x", new Fitness(72, 100), words) })
        {
            var at = call.IndexOf(words, System.StringComparison.Ordinal);

            Assert.True(at > call.IndexOf("if(!w.__slfitness)", System.StringComparison.Ordinal));
            Assert.True(at < call.IndexOf(".apply(", System.StringComparison.Ordinal));
        }
    }

    /// <summary>No player, or a maximum the bar can not be drawn against: the page is told there is nothing to show.</summary>
    [Fact]
    public void No_reading_reaches_the_page_as_nothing_to_show()
    {
        Assert.Equal("{value:-1,max:0}", PageCalls.Reading(null));
        Assert.Equal("{value:-1,max:0}", PageCalls.Reading(new Fitness(50, 0)));
    }
}
