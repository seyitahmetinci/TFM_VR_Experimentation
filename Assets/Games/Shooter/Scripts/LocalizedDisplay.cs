using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

[RequireComponent(typeof(TMP_Text))]
public abstract class LocalizedDisplay : MonoBehaviour
{
    private TMP_Text textComponent;
    private string label;

    // Each child must answer these
    protected abstract LocalizedString LabelSource { get; }
    protected abstract string FallbackLabel { get; }
    protected abstract string Format(string label);

    // A child may change this one
    protected virtual bool HasValue => true;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
        label = FallbackLabel;
    }

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        RefreshLabel();
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private void OnLocaleChanged(Locale _) => RefreshLabel();

    private void RefreshLabel()
    {
        var handle = LabelSource.GetLocalizedStringAsync();
        handle.Completed += op =>
        {
            label = op.Status == AsyncOperationStatus.Succeeded && !string.IsNullOrEmpty(op.Result)
                ? op.Result
                : FallbackLabel;
            Render();
        };
    }

    protected void Render()
    {
        if (textComponent == null || !HasValue) return;

        textComponent.text = Format(label);
    }
}
