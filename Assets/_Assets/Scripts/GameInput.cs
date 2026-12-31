using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    private const string PLAYER_PREFS_BINDINGS = "InputBindings";

    public static GameInput Instance { get; private set; }

    public event EventHandler OnInteraction;
    public event EventHandler OnInteractionAlternate;
    public event EventHandler OnPauseAction;
    public event EventHandler OnBindingRebind;

    public enum Binding
    {
        Move_Up,
        Move_Down,
        Move_Left,
        Move_Right,
        Interact,
        InteractAlternate,
        Pause,
        Gamepad_Interact,
        Gamepad_InteractAlternate,
        Gamepad_Pause,
    }

    private PlayerInputActions playerInputActions;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;

    private void Awake()
    {
        Instance = this;

        playerInputActions= new PlayerInputActions();
        if (PlayerPrefs.HasKey(PLAYER_PREFS_BINDINGS))
        {
            playerInputActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString(PLAYER_PREFS_BINDINGS));
        }
        playerInputActions.Player.Enable();
        playerInputActions.Player.Interact.performed += Interact_performed;
        playerInputActions.Player.InteractAlternate.performed += InteractAlternate_performed;       
        playerInputActions.Player.Pause.performed += Pause_performed;
    }

    private void OnDestroy()
    {
        rebindingOperation?.Dispose();
        playerInputActions.Player.Interact.performed -= Interact_performed;
        playerInputActions.Player.InteractAlternate.performed -= InteractAlternate_performed;
        playerInputActions.Player.Pause.performed -= Pause_performed;
        playerInputActions.Player.Disable();
        playerInputActions.Dispose();
    }

    private void Pause_performed(InputAction.CallbackContext obj)
    {
        OnPauseAction?.Invoke(this, EventArgs.Empty);
    }

    private void InteractAlternate_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractionAlternate?.Invoke(this,EventArgs.Empty);
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteraction?.Invoke(this,EventArgs.Empty);
    }

    public Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();

        inputVector = inputVector.normalized;
        return inputVector;
    }

    public string GetBindingText(Binding binding)
    {
        (InputAction inputAction, int bindingIndex) = GetActionAndIndex(binding);
        return inputAction.bindings[bindingIndex].ToDisplayString();
    }

    public void RebindBinding(Binding binding, Action onActionRebound)
    {
        // Submit still reaches the selected button while a rebind waits for its key.
        if (rebindingOperation != null)
        {
            return;
        }

        (InputAction inputAction, int bindingIndex) = GetActionAndIndex(binding);

        playerInputActions.Player.Disable();

        rebindingOperation = inputAction.PerformInteractiveRebinding(bindingIndex)
            .WithControlsHavingToMatchPath(binding >= Binding.Gamepad_Interact ? "<Gamepad>" : "<Keyboard>")
            .OnComplete(operation => FinishRebind(onActionRebound))
            .OnCancel(operation => FinishRebind(onActionRebound))
            .Start();
    }

    private void FinishRebind(Action onActionRebound)
    {
        rebindingOperation.Dispose();
        rebindingOperation = null;
        playerInputActions.Player.Enable();

        PlayerPrefs.SetString(PLAYER_PREFS_BINDINGS, playerInputActions.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();

        onActionRebound();
        OnBindingRebind?.Invoke(this, EventArgs.Empty);
    }

    // Indexes follow the binding order in "Player Input Actions.inputactions" (Move 0 is the WASD composite).
    private (InputAction, int) GetActionAndIndex(Binding binding)
    {
        PlayerInputActions.PlayerActions player = playerInputActions.Player;
        switch (binding)
        {
            case Binding.Move_Up: return (player.Move, 1);
            case Binding.Move_Down: return (player.Move, 2);
            case Binding.Move_Left: return (player.Move, 3);
            case Binding.Move_Right: return (player.Move, 4);
            case Binding.Interact: return (player.Interact, 0);
            case Binding.InteractAlternate: return (player.InteractAlternate, 0);
            case Binding.Pause: return (player.Pause, 0);
            case Binding.Gamepad_Interact: return (player.Interact, 1);
            case Binding.Gamepad_InteractAlternate: return (player.InteractAlternate, 1);
            case Binding.Gamepad_Pause: return (player.Pause, 1);
            default: throw new ArgumentOutOfRangeException(nameof(binding));
        }
    }
}
