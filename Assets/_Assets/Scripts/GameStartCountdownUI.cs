using TMPro;
using UnityEngine;

public class GameStartCountdownUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;

    private int previousCountdownNumber;

    private void Start()
    {
        KitchenGameManager.Instance.OnStateChanged += (sender, e) =>
            gameObject.SetActive(KitchenGameManager.Instance.IsCountdownToStartActive());
        gameObject.SetActive(false);
    }

    private void Update()
    {
        float timer = KitchenGameManager.Instance.GetCountdownToStartTimer();
        int countdownNumber = Mathf.CeilToInt(timer);
        countdownText.text = countdownNumber.ToString();

        // Each number pops in large and shrinks over its second.
        countdownText.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.4f, timer - (countdownNumber - 1));

        if (previousCountdownNumber != countdownNumber)
        {
            previousCountdownNumber = countdownNumber;
            SoundManager.Instance.PlayCountdownSound();
        }
    }
}
