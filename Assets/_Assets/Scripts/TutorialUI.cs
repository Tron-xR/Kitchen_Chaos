using TMPro;
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyMoveText;
    [SerializeField] private TextMeshProUGUI keyInteractText;
    [SerializeField] private TextMeshProUGUI keyInteractAlternateText;
    [SerializeField] private TextMeshProUGUI keyPauseText;
    [SerializeField] private TextMeshProUGUI gamepadInteractText;
    [SerializeField] private TextMeshProUGUI gamepadInteractAlternateText;
    [SerializeField] private TextMeshProUGUI gamepadPauseText;

    private void Start()
    {
        GameInput.Instance.OnBindingRebind += (sender, e) => UpdateVisual();
        KitchenGameManager.Instance.OnStateChanged += (sender, e) => gameObject.SetActive(false);
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        GameInput gameInput = GameInput.Instance;
        keyMoveText.text = string.Join(" ",
            gameInput.GetBindingText(GameInput.Binding.Move_Up),
            gameInput.GetBindingText(GameInput.Binding.Move_Left),
            gameInput.GetBindingText(GameInput.Binding.Move_Down),
            gameInput.GetBindingText(GameInput.Binding.Move_Right));
        keyInteractText.text = gameInput.GetBindingText(GameInput.Binding.Interact);
        keyInteractAlternateText.text = gameInput.GetBindingText(GameInput.Binding.InteractAlternate);
        keyPauseText.text = gameInput.GetBindingText(GameInput.Binding.Pause);
        gamepadInteractText.text = gameInput.GetBindingText(GameInput.Binding.Gamepad_Interact);
        gamepadInteractAlternateText.text = gameInput.GetBindingText(GameInput.Binding.Gamepad_InteractAlternate);
        gamepadPauseText.text = gameInput.GetBindingText(GameInput.Binding.Gamepad_Pause);
    }
}
