
using MudSharp.Communication.Language;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine.Outputs;

namespace MudSharp.PerceptionEngine.Handlers;

public class NonPlayerOutputHandler : IOutputHandler
{
    public IPerceiver Perceiver { get; protected set; }

    public bool HasBufferedOutput => false;

    public string BufferedOutput => null;

    public bool Send(string text, bool newline = true, bool nopage = false)
    {
        return false;
    }

    public bool Send(IOutput output, bool newline = true, bool nopage = false)
    {
        if (Perceiver is ICharacter observer &&
            output is LanguageOutput { IsNpcAgentEligibleSpeech: true } languageOutput &&
            languageOutput.LanguageInfo is SpokenLanguageInfo speech &&
            speech.Origin is ICharacter speaker &&
            !ReferenceEquals(observer, speaker) &&
            NpcAgentSpeech.TryGetConversation(speech.Provenance, speaker, out var conversation) &&
            Equals(observer.Location, speaker.Location))
        {
            // Only one consumer may make a perception check for this delivery.
            if (NpcAgentRuntime.ListenEligible(observer, speaker, speech.Target, conversation))
            {
                if (!output.ShouldSee(Perceiver)) return false;
                var perceivedText = output.ParseFor(Perceiver);
                NpcAgentRuntime.ObserveSpeech(observer, speaker, speech.Target, perceivedText,
                    speech.Provenance?.Id ?? languageOutput.UtteranceId, conversation);
            }
            else if (conversation is null && ReferenceEquals(speech.Target, observer) && output.ShouldSee(Perceiver))
            {
                ReactAI.Listen(observer, speaker, speech);
            }
        }

        return false;
    }

    public bool SendPrompt()
    {
        return false;
    }

    public void Flush()
    {
    }

    public bool Register(IPerceiver perceiver)
    {
        Perceiver = perceiver;
        if (perceiver != null && perceiver.OutputHandler == null)
        {
            perceiver.Register(this);
        }

        return true;
    }

    public bool QuietMode { get; set; }

    public void More()
    {
        // Do nothing
    }
}
