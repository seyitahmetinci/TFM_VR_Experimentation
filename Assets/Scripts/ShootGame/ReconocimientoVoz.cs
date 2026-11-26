using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class ReconocimientoVoz : Gun
{
    KeywordRecognizer keywordRecognizer;
    Dictionary<string, Action> wordsToActions;

    void Start()
    {
        wordsToActions = new Dictionary<string, Action>();
        wordsToActions.Add("shoot", Shoot);
        keywordRecognizer = new KeywordRecognizer(wordsToActions.Keys.ToArray(), ConfidenceLevel.Low);
        keywordRecognizer.OnPhraseRecognized += WordRecognizer;
        keywordRecognizer.Start();
    }

    void Update()
    {
        Puntaje();
    }

    void WordRecognizer(PhraseRecognizedEventArgs word)
    {
        Debug.Log(word.text);
        wordsToActions[word.text].Invoke();
    }

}
