using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionAsset inputs;
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float enableInputDelay;
    public float MouseSensitivity => mouseSensitivity;

    [Header("Script References")]
    [SerializeField] private PlayerController playerController;

    // Action Maps
    private InputActionMap movementMap;
    private InputActionMap interactionMap;

    // Actions
    private InputAction move;
    private InputAction turn;
    private InputAction jump;
    private InputAction interact;
    private InputAction run;
    private InputAction turnObject;
    private InputAction turnLaserMachine;
    private InputAction toggleLaser;
    private InputAction closeLaserPOV;

    // Events
    public static event Action<bool> OnTurnObjectEvent;
    public static event Action OnCloseLaserPOV;

    // Laser Machine Events
    public static event Action<Vector2> OnLaserMachineTurned;
    public static event Action OnToggleLaser;

    // Player Event
    public event Action<Vector2> OnMoveEvent;   // Public event kapsülleme örneğidir
    public event Action<Vector2> OnTurnEvent;   // Diğer scriptler Invoke edemez
    public event Action<bool> OnRunEvent;
    public static event Action<bool> OnLockingPlayer;
    public static event Action OnInteractionEvent;
    public event Action OnJumpEvent;

    void OnEnable()
    {
        SubscribeToInputEvents();
        playerController.OnAnchored += AnchorPlayer;
        UIManager.OnMenusToggled += AnchorPlayer;                    // Herhangi bir menü açildiğinda karakteri kilitle ( hem mouse, hem klavye )
        Teleporter.OnTeleporting += AnchorPlayer;
    }

    void OnDisable()
    {
        UnsubscribeFromInputEvents();
        playerController.OnAnchored -= AnchorPlayer;
        UIManager.OnMenusToggled -= AnchorPlayer;
        Teleporter.OnTeleporting -= AnchorPlayer;
    }

    void Awake()
    {
        AssignInputActions();
        inputs.Disable();
    }

    void Start()
    {
        Invoke("EnableInputActions", enableInputDelay);
    }

    #region --- Input Functions ---

    /*---------- Movement ----------*/

    private void HandleMovePerformed(InputAction.CallbackContext context)
    {
        OnMoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    /*---*/

    private void HandleMoveCanceled(InputAction.CallbackContext context)
    {
        OnMoveEvent?.Invoke(Vector2.zero);
    }

    /*------------ Run --------------*/

    private void StartRunning(InputAction.CallbackContext context)
    {
        OnRunEvent?.Invoke(true);
    }

    /*---*/

    private void StopRunning(InputAction.CallbackContext context)
    {
        OnRunEvent?.Invoke(false);
    }

    /*----------- Mouse & Turn --------------*/

    private void ReadMouseInput(InputAction.CallbackContext context)
    {
        OnTurnEvent?.Invoke(context.ReadValue<Vector2>());
    }

    /*---*/

    private void SetCursorState(bool isLocked)
    {
        Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isLocked;
    }

    /*---*/

    private void SetPlayerInteractionState(bool isUIOpen)
    {
        if (isUIOpen)
        {
            interact.Disable();
        }
        else
        {
            interact.Enable();
        }
    }

    /*---*/

    private void StopCharacterTurning(InputAction.CallbackContext context)
    {
        OnTurnEvent?.Invoke(Vector2.zero);
    }

    /*---*/

    private void RotateLaserMachine(InputAction.CallbackContext context)
    {
        OnLaserMachineTurned?.Invoke(context.ReadValue<Vector2>());
    }

    private void StopRotatingLaserMachine(InputAction.CallbackContext context)
    {
        OnLaserMachineTurned?.Invoke(Vector2.zero);
    }

    /*--------- Interaction ---------*/

    private void AnchorPlayer(bool isAnchored,bool isCursorLocked)
    {
        // Movement
        if (isAnchored)
            movementMap.Disable();
        else
            movementMap.Enable();

        // Cursor
        SetCursorState(isCursorLocked);

        // Interaction
        SetPlayerInteractionState(isAnchored);

        OnLockingPlayer?.Invoke(isAnchored);
    }

    /*---*/

    private void ToggleLaserState(InputAction.CallbackContext context)
    {
        OnToggleLaser?.Invoke();
    }

    /*---*/

    private void CloseLaserPOV(InputAction.CallbackContext context)
    {
        OnCloseLaserPOV?.Invoke();
    }

    /*---*/

    private void CheckForInteractions(InputAction.CallbackContext context)
    {
        OnInteractionEvent?.Invoke();
    }

    /*---*/

    private void RotateObject(InputAction.CallbackContext context)
    {
        OnTurnObjectEvent?.Invoke(true);
    }

    /*---*/

    private void StopRotatingObject(InputAction.CallbackContext context)
    {
        OnTurnObjectEvent?.Invoke(false);
    }

    /*---*/

    private void ResetCharacterState()
    {
        movementMap.Enable();
        SetCursorState(true);                          
    }

    /*------------ Jump --------------*/

    private void HandleJumpInput(InputAction.CallbackContext context)
    {
        OnJumpEvent?.Invoke();
    }

    /*---------- Assigns ------------*/

    private void AssignInputActions()
    {
        movementMap = inputs.FindActionMap("Movement");
        move = movementMap.FindAction("Move");
        turn = movementMap.FindAction("Turn");
        jump = movementMap.FindAction("Jump");
        run = movementMap.FindAction("Run");
        
        interactionMap = inputs.FindActionMap("Interaction");
        interact = interactionMap.FindAction("Interaction");
        turnObject = interactionMap.FindAction("TurnObject");
        turnLaserMachine = interactionMap.FindAction("TurnLaserMachine");
        toggleLaser = interactionMap.FindAction("ToggleLaser");
        closeLaserPOV = interactionMap.FindAction("CloseLaserPOV");
    }

    /*---*/

    private void SubscribeToInputEvents()
    {
        move.performed += HandleMovePerformed;
        move.canceled += HandleMoveCanceled;

        turn.performed += ReadMouseInput;
        turn.canceled += StopCharacterTurning;

        interact.performed += CheckForInteractions;

        run.performed += StartRunning;
        run.canceled += StopRunning;

        jump.performed += HandleJumpInput;

        turnObject.started += RotateObject;
        turnObject.canceled += StopRotatingObject;

        turnLaserMachine.performed += RotateLaserMachine;
        turnLaserMachine.canceled += StopRotatingLaserMachine;

        toggleLaser.started += ToggleLaserState;

        closeLaserPOV.started += CloseLaserPOV;
    }

    /*---*/

    private void UnsubscribeFromInputEvents()
    {
        move.performed -= HandleMovePerformed;
        move.canceled -= HandleMoveCanceled;

        turn.performed -= ReadMouseInput;
        turn.canceled -= StopCharacterTurning;

        interact.performed -= CheckForInteractions;

        run.performed -= StartRunning;
        run.canceled -= StopRunning;

        jump.performed -= HandleJumpInput;

        turnObject.started -= RotateObject;
        turnObject.canceled -= StopRotatingObject;

        turnLaserMachine.performed -= RotateLaserMachine;
        turnLaserMachine.canceled -= StopRotatingLaserMachine;

        toggleLaser.started -= ToggleLaserState;
        closeLaserPOV.started -= CloseLaserPOV;
    }

    /*---*/

    private void EnableInputActions()
    {
        inputs.Enable();
    }

    #endregion
}
