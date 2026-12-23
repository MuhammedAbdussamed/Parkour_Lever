using TMPro;
using UnityEngine;
using UnityEngine.UI; 

public class LaserMachine : MonoBehaviour
{
    [Header("Laser Collision Layer")]
    [SerializeField] private LayerMask laserCollisionLayer;

    [Header("Laser")]
    private LineRenderer outerLaser;
    private LineRenderer innerLaser;
    private float laserDistance = 100f;

    // Components
    private Rigidbody laserMachRb;
    
    // Childs
    private Transform laserExitPoint;
    [SerializeField] private Transform laserMachCam;

    // Crosshair Effects
    private Image crosshairEffect;

    // Variables
    public float turnSpeed;
    public bool isActive;
    public bool isSelected;
    private Vector2 turnValue;

    void OnEnable()
    {
        InputManager.OnLaserMachineTurned += SetRotationInput;
        InputManager.OnToggleLaser += ToggleLaser;
        InputManager.OnCloseLaserPOV += CloseLaserPOV;
    }

    void OnDisable()
    {
        InputManager.OnLaserMachineTurned -= SetRotationInput;
        InputManager.OnToggleLaser -= ToggleLaser;
        InputManager.OnCloseLaserPOV -= CloseLaserPOV;
    }

    void Awake()
    {
        // Childs
        outerLaser = transform.Find("OuterLaser").GetComponent<LineRenderer>();
        innerLaser = transform.Find("InnerLaser").GetComponent<LineRenderer>();
        crosshairEffect = transform.Find("LaserMachCam/LaserPOV/CrosshairEffect").GetComponent<Image>();
        laserExitPoint = transform.Find("LaserExitPoint");

        // Components
        laserMachRb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isActive)
        {
            EmitLaserBeam();
            SetCrosshairEffect();
        }
    }

    void FixedUpdate()
    {
        UpdateCameraRotation();
    }

    #region ----- Functions -----

    /*--------------Laser--------------*/

    private void ToggleLaser()
    {
        if (!isSelected) return;

        isActive = !isActive;
        SetLaserRenderers(isActive);
    }

    /*---*/

    private void SetLaserRenderers(bool isEnabled)
    {
        outerLaser.enabled = isEnabled;
        innerLaser.enabled = isEnabled;
    }

    /*---*/

    private void EmitLaserBeam()
    {
        Vector3 startPosition = laserExitPoint.position;
        Vector3 direction = transform.right;

        Vector3 endPosition = startPosition + direction * laserDistance;

        if (Physics.Raycast(startPosition, direction, out RaycastHit hit,
            laserDistance, laserCollisionLayer))
        {
            endPosition = hit.point;
        }

        // Outer Laser
        outerLaser.SetPosition(0, startPosition);
        outerLaser.SetPosition(1, endPosition);

        // Inner Laser
        innerLaser.SetPosition(0, startPosition);
        innerLaser.SetPosition(1, endPosition);   
    }

    /*---*/

    private void SetCrosshairEffect()
    {
        Color newColor = crosshairEffect.color;

        newColor.a = Mathf.Lerp(newColor.a, 1f, 2f * Time.deltaTime);

        crosshairEffect.color = newColor;
    }

    /*------------Movement--------------*/

    private void SetRotationInput(Vector2 turnValue)
    {
        if (isSelected)
        {
            this.turnValue = turnValue;
        }
    }

    /*--------------Camera--------------*/

    private void UpdateCameraRotation()
    {
        Vector2 direction = Vector2.ClampMagnitude(turnValue, 1f);

        Quaternion targetRotation = Quaternion.Euler(
            0f,
            laserMachRb.rotation.eulerAngles.y + direction.x * turnSpeed * Time.fixedDeltaTime,
            laserMachRb.rotation.eulerAngles.z + direction.y * turnSpeed * Time.fixedDeltaTime
        );

        laserMachRb.MoveRotation(targetRotation);
    }

    /*---*/

    public void ActivateCamera()
    {
        laserMachCam.gameObject.SetActive(true);
    }

    /*---*/

    private void CloseLaserPOV()
    {
        laserMachCam.gameObject.SetActive(false);
        isSelected = false;
    }

    #endregion
}
