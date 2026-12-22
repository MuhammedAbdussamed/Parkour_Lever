using System;
using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Script References")]
    [SerializeField] private InputManager inputManager;
    private Interact interactScript;
    private PlayerStats playerStats;
    private GroundChecker groundChecker;

    // Events
    public event Action<bool, bool> OnAnchored;

    // Components
    private Rigidbody rb;

    // Variables
    private Vector2 movementDirection;
    private Vector2 mouseTurnValue;
    private bool isShiftPressed;
    private bool isResting;

    void OnEnable()
    {
        inputManager.OnMoveEvent += ReadMoveInputValue;
        inputManager.OnTurnEvent += ReadMouseTurnValue;
        inputManager.OnRunEvent += ShiftPressedControl;
        inputManager.OnJumpEvent += Jump;
        interactScript.OnInteractAnchored += SetAnchoring;
    }

    void OnDisable()
    {
        inputManager.OnMoveEvent -= ReadMoveInputValue;
        inputManager.OnTurnEvent -= ReadMouseTurnValue;
        inputManager.OnRunEvent -= ShiftPressedControl;
        inputManager.OnJumpEvent -= Jump;
        interactScript.OnInteractAnchored -= SetAnchoring;
    }

    void Awake()
    {
        groundChecker = GetComponent<GroundChecker>();
        playerStats = GetComponent<PlayerStats>();
        interactScript = GetComponent<Interact>();

        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Turn();
        Run();
    }

    private void FixedUpdate()
    {
        Move();
    }

    #region -------Functions-------

    /*-------- Read Values --------*/

    private void ReadMoveInputValue(Vector2 moveInputValue)
    {
        movementDirection = moveInputValue;
    }

    /*---*/

    private void ReadMouseTurnValue(Vector2 turnValue)
    {
        mouseTurnValue.x = turnValue.x;
    }

    /*---------- Movement ----------*/

    private void Move()
    {
        if (playerStats.isAnchored)
            return;

        Vector3 lookDirection = transform.forward;
        Vector3 rightDirection = transform.right;

        Vector3 direction =
            lookDirection * movementDirection.y +
            rightDirection * movementDirection.x;

        rb.linearVelocity = new Vector3(
            direction.x * playerStats.characterSpeed,
            rb.linearVelocity.y,
            direction.z * playerStats.characterSpeed
        );
    }

    /*---*/

    private void Turn()
    {
        rb.MoveRotation(
            rb.rotation * Quaternion.Euler(0f, mouseTurnValue.x * inputManager.MouseSensitivity, 0f)
        );

        mouseTurnValue.x = 0f;
    }

    /*---*/

    private void Jump()
    {
        if (groundChecker.OnGround)
        {
            rb.AddForce(Vector3.up * playerStats.jumpPower, ForceMode.Impulse);
        }
    }

    /*---*/

    /*-------------- Run --------------*/

    private void ShiftPressedControl(bool isShiftPressed)
    {
        this.isShiftPressed = isShiftPressed;
    }

    /*---*/

    private void Run()
    {
        if (!isShiftPressed || playerStats.currentStamina < 0.1f)
        {
            playerStats.characterSpeed = Mathf.Lerp(
                playerStats.characterSpeed,
                playerStats.defaultCharacterSpeed,
                1f
                );

            if (!isResting)
            { StartCoroutine(IncreaseStamina(1)); }
        }

        else
        {
            playerStats.characterSpeed = Mathf.Lerp(
                playerStats.characterSpeed,
                playerStats.defaultCharacterSpeed * playerStats.maxSpeed / playerStats.defaultCharacterSpeed,
                1f
            );

            DecreaseStamina();
        }
    }

    /*--------------- Stamina ---------------*/

    IEnumerator IncreaseStamina(int valueSign)      // +1 = Stamina artar. -1 = Stamina azalır
    {
        isResting = true;
        yield return new WaitForSeconds(playerStats.stayTiredDuration);

        while (playerStats.currentStamina < playerStats.maxStamina && !isShiftPressed)
        {
            playerStats.currentStamina += Time.deltaTime * playerStats.staminaIncreasingValue;
            yield return null;
        }

        isResting = false;
    }

    /*---*/

    private void DecreaseStamina()
    {
        playerStats.currentStamina -= Time.deltaTime * playerStats.staminaIncreasingValue;
    }

    /*--------------- Interact ---------------*/

    private void SetAnchoring(bool isCursorLocked)
    {
        OnAnchored?.Invoke(playerStats.isAnchored, isCursorLocked);
    }

    #endregion
}




