using System;
using System.IO;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using ExiledToolkit.Web;
using FitnessBar.Core;

namespace FitnessBar.Adapters;

/// <summary>
/// The plugin's contact with the game's web view: it runs JavaScript there and reads the answer. Each call carries the
/// player's Fitness as it is at that moment; nothing in the game's state is written. All members run on Unity's main
/// thread; the web view's callback only stores the answer, and the next frame hands it to <see cref="PageWatch"/>.
/// </summary>
internal sealed class BarPage
{
    private const string ScriptResource = "FitnessBar.fitnessbar.js";

    private readonly PageWatch _watch = new();
    private readonly ReplySlot _replies = new();
    private readonly ReplySlot _hideReplies = new();
    private readonly WordsDue _words = new(BarTexts.Words.Script);
    private readonly Action<string> _log;
    private string? _script;
    private bool _isOn = true;
    private bool _isHideDue;

    /// <summary>Set from the settings. Turning it off takes the strip off the page at the next frame.</summary>
    public bool IsOn
    {
        set
        {
            if (_isOn && !value) _isHideDue = true;

            _isOn = value;
        }
    }

    public BarPage(Action<string> log)
    {
        _log = log;
    }

    public void Tick(double now)
    {
        if (!_isOn)
        {
            if (_isHideDue) Hide();

            return;
        }

        var turn = _watch.Step(now, _replies.Take());

        if (turn.LogLine != null) _log(turn.LogLine);

        if (turn.Send == PageSend.Nothing) return;

        var fitness = PlayerFitness.Read();

        if (!_watch.Wants(fitness != null, now)) return;

        var isInstall = turn.Send == PageSend.Install;

        if (isInstall) _words.Forget();

        var words = _words.Take(GameLanguage.IsChinese());
        var javaScript = isInstall ? PageCalls.Install(Script(), fitness, words) : PageCalls.Check(fitness, words);

        if (Run(javaScript, now) is { } line) _log(line);
    }

    /// <summary>
    /// A reading with no value takes the strip away (fitnessbar.js apply). The answer is not waited for: with no page or
    /// no script there is no strip to take away, and a reloaded page starts without one.
    /// </summary>
    private void Hide()
    {
        _isHideDue = false;

        if (!WebUi.TryRun(PageCalls.Check(null, ""), _hideReplies, out var failure) && failure != null)
            _log("taking the Fitness strip off the page failed: " + failure.Message);
    }

    /// <summary>Sends the call; returns a line for the log when it could not leave.</summary>
    private string? Run(string javaScript, double now)
    {
        if (WebUi.TryRun(javaScript, _replies, out var failure)) return null;

        _words.Forget();

        return failure == null ? _watch.NotSent(now) : _watch.RunFailed(now, failure.Message);
    }

    /// <summary>Read on first need: most launches send it once, and some never reach a page that wants it.</summary>
    private string Script()
    {
        if (_script != null) return _script;

        using var stream = typeof(BarPage).Assembly.GetManifestResourceStream(ScriptResource) ?? throw new InvalidOperationException(ScriptResource + " is not embedded");
        using var reader = new StreamReader(stream);

        return _script = reader.ReadToEnd();
    }
}
