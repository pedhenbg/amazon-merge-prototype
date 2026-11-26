using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string localizationKey;

    private TextMeshProUGUI _textComponent;

    private void Awake()
    {
        _textComponent = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        UpdateText();
    }

    public void UpdateText()
    {
        if (_textComponent == null)
        {
            _textComponent = GetComponent<TextMeshProUGUI>();
        }

        if (_textComponent != null && !string.IsNullOrEmpty(localizationKey))
        {
            _textComponent.text = LocalizationManager.Get(localizationKey);
        }
    }
}