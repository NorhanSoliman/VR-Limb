
using UnityEngine;
using UnityEngine.Windows.Speech;

public class VoiceCommandTest : MonoBehaviour
{
    private KeywordRecognizer recognizer;

    private readonly string[] commands =
    {
        "flex",
        "extend",
        "inward",
        "outward"
    };

    void Start()
    {
        foreach (string device in Microphone.devices)
        {
            Debug.Log("Microphone: " + device);
        }

        recognizer = new KeywordRecognizer(
            commands,
            ConfidenceLevel.Medium
        );

        recognizer.OnPhraseRecognized += OnCommand;
        recognizer.Start();

        Debug.Log("Listening for voice commands...");
    }

    private void OnCommand(PhraseRecognizedEventArgs args)
    {
        Debug.Log(
            "Command: " + args.text +
            " | Confidence: " + args.confidence
        );
    }

    void OnDestroy()
    {
        if (recognizer != null)
        {
            recognizer.OnPhraseRecognized -= OnCommand;

            if (recognizer.IsRunning)
                recognizer.Stop();

            recognizer.Dispose();
        }
    }
}
