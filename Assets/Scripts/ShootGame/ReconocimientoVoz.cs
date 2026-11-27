using UnityEngine;
using UnityEngine.Windows.Speech;

public class ReconocimientoVoz : Gun
{
    private KeywordRecognizer _keywordRecognizer;
    private const string ShootWord = "shoot";

    private void Start()
    {
        _keywordRecognizer = new KeywordRecognizer(new[] {ShootWord}, ConfidenceLevel.Low);
        _keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
        _keywordRecognizer.Start();
    }

    private void OnPhraseRecognized(PhraseRecognizedEventArgs phrase)
    {
        Debug.Log(phrase.text);
        Shoot();
    }

    private void OnDestroy()
    {
        if (_keywordRecognizer == null) return;

        _keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;
        _keywordRecognizer.Stop();
        _keywordRecognizer.Dispose();
    }

}
