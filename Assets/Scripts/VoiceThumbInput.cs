using System;
using UnityEngine;
using UnityEngine.Windows.Speech;

[DisallowMultipleComponent]
public class VoiceThumbInput : MonoBehaviour
{
    [SerializeField] private ExtraLimbController thumbController;
    [SerializeField] private ConfidenceLevel minimumConfidence = ConfidenceLevel.Medium;

    private KeywordRecognizer recognizer;
    private readonly string[] commands = { "flex", "extend", "inward", "outward" };

    private void OnEnable()
    {
        if (thumbController == null)
        {
            Debug.LogError("Assign ThumbPivot's ExtraLimbController.", this);
            return;
        }

        if (!PhraseRecognitionSystem.isSupported)
        {
            Debug.LogError("Windows phrase recognition is not supported on this system.", this);
            return;
        }

        try
        {
            recognizer = new KeywordRecognizer(commands, minimumConfidence);
            recognizer.OnPhraseRecognized += OnCommand;
            recognizer.Start();
            Debug.Log("Voice input listening: flex, extend, inward, outward.", this);
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not start voice recognition: " + ex.Message, this);
            StopListening();
        }
    }

    private void OnCommand(PhraseRecognizedEventArgs args)
    {
        Debug.Log($"Voice: {args.text} | confidence: {args.confidence}", this);
        // PalmAnchor hides ThumbMount when tracking is lost. Ignore commands then.
        if (thumbController == null || !thumbController.isActiveAndEnabled)
        {
            Debug.LogWarning("Command ignored: thumb controller is inactive.", this);
            return;
        }

        switch (args.text.ToLowerInvariant())
        {
            case "flex": thumbController.Flex(); break;
            case "extend": thumbController.Extend(); break;
            case "inward": thumbController.Inward(); break;
            case "outward": thumbController.Outward(); break;
        }
    }

    private void OnDisable() => StopListening();

    private void StopListening()
    {
        if (recognizer == null) return;
        recognizer.OnPhraseRecognized -= OnCommand;
        if (recognizer.IsRunning) recognizer.Stop();
        recognizer.Dispose();
        recognizer = null;
    }
}
