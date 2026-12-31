using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryResultUI : MonoBehaviour
{
    [SerializeField] private GameObject popup;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Color successColor;
    [SerializeField] private Color failedColor;
    [SerializeField] private Sprite successSprite;
    [SerializeField] private Sprite failedSprite;

    private const float SHOW_TIME = 1f;
    private float showTimer;

    private void Start()
    {
        DeliveryManager.Instance.OnRecipeSuccess += (sender, e) => Show(successColor, successSprite, "DELIVERY\nSUCCESS");
        DeliveryManager.Instance.OnRecipeFailed += (sender, e) => Show(failedColor, failedSprite, "DELIVERY\nFAILED");
        popup.SetActive(false);
    }

    private void Update()
    {
        if (!popup.activeSelf)
        {
            return;
        }

        showTimer -= Time.deltaTime;
        float popTime = 0.15f;
        popup.transform.localScale = Vector3.one * Mathf.Clamp01((SHOW_TIME - showTimer) / popTime);
        if (showTimer <= 0f)
        {
            popup.SetActive(false);
        }
    }

    private void Show(Color color, Sprite sprite, string message)
    {
        backgroundImage.color = color;
        iconImage.sprite = sprite;
        messageText.text = message;
        showTimer = SHOW_TIME;
        popup.transform.localScale = Vector3.zero;
        popup.SetActive(true);
    }
}
