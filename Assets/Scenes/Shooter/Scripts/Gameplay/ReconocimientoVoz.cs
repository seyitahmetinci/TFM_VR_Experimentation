using UnityEngine;
using UnityEngine.Windows.Speech;

public class ReconocimientoVoz : Gun
{
    private KeywordRecognizer keywordRecognizer;
    private const string ShootWord = "shoot";

    protected override void Start()
    {
        base.Start(); // creates the bullet pool
        keywordRecognizer = new KeywordRecognizer(new[] {ShootWord}, ConfidenceLevel.Low);
        keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
        keywordRecognizer.Start();
    }

    private void OnPhraseRecognized(PhraseRecognizedEventArgs phrase)
    {
        Debug.Log(phrase.text);
        Shoot();
    }

    private void OnDestroy()
    {
        if (keywordRecognizer == null) return;

        keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;
        keywordRecognizer.Stop();
        keywordRecognizer.Dispose();
    }

}
