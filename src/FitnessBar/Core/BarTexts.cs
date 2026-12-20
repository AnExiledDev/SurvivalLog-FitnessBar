using ExiledToolkit.Kit;
using ExiledToolkit.Web;

namespace FitnessBar.Core;

/// <summary>The strip's name and the lines in its hover box. fitnessbar.js reads them by name.</summary>
public static class BarTexts
{
    public static readonly Phrase Name = new("Fitness", "健康");
    public static readonly Phrase About = new("High Fitness lowers your chance of getting sick. Below 30 you become Weakened. Staying Hungry or Fatigued for too long lowers it.", "良好的健康可以降低生病的概率。低于30会陷入「亚健康」。长期「饥饿」或「疲劳」会降低健康。");
    public static readonly Phrase Weakened = new("Below 30, so you are Weakened.", "低于30，你处于「亚健康」状态。");
    public static readonly Phrase Low = new("Close to Weakened: lose {0} more and you drop below 30.", "接近「亚健康」：再降低 {0} 点就会低于30。");
    public static readonly Phrase Fine = new("{0} points above 30, where Weakened starts.", "比「亚健康」的界线30高 {0} 点。");
    public static readonly Phrase Raise = new("Food that gives Fitness raises it.", "食用带有健康加成的食物可以提高健康。");

    /// <summary>The words as fitnessbar.js reads them. They go inside the call that finds the frame, so <c>w</c> is the CoreUI1 window.</summary>
    public static readonly PageWords Words = new("w.__slfitnessWords", new[]
    {
        ("name", Name), ("about", About), ("weakened", Weakened), ("low", Low), ("fine", Fine), ("raise", Raise)
    });
}

/// <summary>
/// Hands the page its words with every install, and with a check only when the game's language or translation changed
/// since the last send, so the checks every couple of seconds stay small.
/// </summary>
public sealed class WordsDue
{
    private (bool IsChinese, int Translation)? _sentIn;

    public string Take(bool isInstall, bool isChinese)
    {
        var due = (isChinese, Translation.Version);

        if (!isInstall && _sentIn == due) return "";

        _sentIn = due;

        return BarTexts.Words.Script(isChinese);
    }

    /// <summary>The call that carried them did not leave, so the next one carries them again.</summary>
    public void Forget() => _sentIn = null;
}
