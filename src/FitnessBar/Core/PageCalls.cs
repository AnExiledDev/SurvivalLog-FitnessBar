using System.Globalization;
using ExiledToolkit.Web;

namespace FitnessBar.Core;

/// <summary>
/// The JavaScript the plugin runs in the game's web view. The web view runs it in Root.html; the HUD's stat bars live in
/// the CoreUI1 page, an iframe inside Root, so every call first finds that frame and then talks to fitnessbar.js inside
/// it. Each call answers with one of the <see cref="PageAnswer"/> strings. A call carries the strip's words when they are
/// due (<see cref="WordsDue"/>); otherwise <c>words</c> is empty.
/// </summary>
public static class PageCalls
{
    private const string Api = "w.__slfitness";

    /// <summary>The frame search the other CoreUI1 mods use: the iframe whose page is CoreUI1.html.</summary>
    private const string FindFrame =
        "var fs=document.querySelectorAll('iframe'),w=null;" +
        "for(var i=0;i<fs.length;i++){var c=fs[i].contentWindow;if(!c)continue;" +
        "try{if(!/CoreUI1\\.html/i.test(String(c.location)))continue;}catch(e){continue;}w=c;break;}" +
        "if(!w)return '" + PageAnswer.NoPage + "';";

    /// <summary>Cheap enough to send every couple of seconds: says whether the script is there, and hands it the reading again.</summary>
    public static string Check(Fitness? fitness, string words) =>
        Wrap($"if(!{Api})return '{PageAnswer.Missing}';{words}{Apply(fitness)}");

    /// <summary>Evaluates the script inside the CoreUI1 frame, so it sees that page's Vue app, styles and click-through.</summary>
    public static string Install(string script, Fitness? fitness, string words) =>
        Wrap($"w.eval({JsText.Literal(script)});if(!{Api})return '{PageAnswer.InstallLeftNothing}';{words}{Apply(fitness)}");

    /// <summary>The reading as the page script takes it. With no player, or nothing drawable, the value is -1.</summary>
    public static string Reading(Fitness? fitness)
    {
        var shown = fitness is { IsDrawable: true } drawable ? drawable : new Fitness(-1, 0);

        return $"{{value:{Number(shown.Value)},max:{Number(shown.Max)}}}";
    }

    private static string Apply(Fitness? fitness) => $"return String({Api}.apply({Reading(fitness)}));";

    private static string Wrap(string body) => "(function(){try{" + FindFrame + body + "}catch(e){return 'error: '+e;}})()";

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
}
