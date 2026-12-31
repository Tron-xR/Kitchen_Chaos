using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{
    [SerializeField] private Button soundEffectsButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private TextMeshProUGUI soundEffectsText;
    [SerializeField] private TextMeshProUGUI musicText;
    [SerializeField] private GameObject pressToRebindKey;

    private Action onCloseButtonAction;

    private void Awake()
    {
        soundEffectsButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.ChangeVolume();
            UpdateVisual();
        });
        musicButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.ChangeVolume();
            UpdateVisual();
        });
        closeButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
            onCloseButtonAction?.Invoke();
        });

        foreach (RebindButtonUI rebindButtonUI in GetComponentsInChildren<RebindButtonUI>(true))
        {
            rebindButtonUI.Initialize(pressToRebindKey);
        }
    }

    private void Start()
    {
        KitchenGameManager.Instance.OnGameUnpaused += (sender, e) => gameObject.SetActive(false);
        pressToRebindKey.SetActive(false);
        UpdateVisual();
        gameObject.SetActive(false);
    }

    private void UpdateVisual()
    {
        soundEffectsText.text = "Sound Effects: " + Mathf.RoundToInt(SoundManager.Instance.GetVolume() * 10f);
        musicText.text = "Music: " + Mathf.RoundToInt(MusicManager.Instance.GetVolume() * 10f);
    }

    public void Show(Action onCloseButtonAction)
    {
        this.onCloseButtonAction = onCloseButtonAction;
        gameObject.SetActive(true);
        soundEffectsButton.Select();
    }
}
