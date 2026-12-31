using System;
using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class Teleporter : BaseInteractable
{
    [Header("Lights")]
    [SerializeField] private GameObject[] lights;

    [Header("Lights Material")]
    [SerializeField] private Material turnOnLightMaterial;

    [Header("Teleport Effect")]
    [SerializeField] private VisualEffect teleportEffect;

    [Header("Teleport Point")]
    [SerializeField] private Transform teleportPoint;

    // Childs
    private Transform teleporterPlate;

    // PLayer Transform Point
    private Transform playerTransformPoint;

    // Player Ref
    [SerializeField] private Transform playerTransform;
    private Transform playerCamera;

    // Events
    public static event Action<bool,bool> OnTeleporting;
    public static event Action<Teleporter> OnScreenBorderChanged;

    void OnEnable()
    {
        ScenePassUI.OnTeleportCompleted += TeleportPlayer;
    }

    void OnDisable()
    {
        ScenePassUI.OnTeleportCompleted -= TeleportPlayer;
    }

    void Awake()
    {
        // Player References
        playerTransform = GameObject.FindWithTag("Player").transform;
        playerCamera = GameObject.FindWithTag("PlayerCamera").transform;

        // Childs
        playerTransformPoint = transform.Find("PlayerPosition");
        teleporterPlate = transform.Find("TeleporterPlate");
    }

    #region ----- Functions -----

    IEnumerator PlayTeleportRituel()
    {
        RotateTeleporterPlate();

        OnTeleporting?.Invoke(true, true);
        OnScreenBorderChanged?.Invoke(this);

        StartCoroutine(EnableEmission());

        yield return new WaitForSeconds(2.5f);

        SetCharacterPos();

        yield return new WaitForSeconds(1);

        OpenTeleportEffect();
    }

    /*---------------------------------------*/

    private void RotateTeleporterPlate()
    {
        TurnObject plateTurningScp = teleporterPlate.GetComponent<TurnObject>();
        plateTurningScp.enabled = true;
    }

    /*---------------------------------------*/

    public override void InteractFunction()
    {
        StartCoroutine(PlayTeleportRituel());
    }

    /*---------------------------------------*/

    private void TeleportPlayer(Teleporter currentTeleport)
    {
        if(currentTeleport == this)
        {
            playerTransform.position = teleportPoint.position;
        }

        StartCoroutine(SetCharacterClamp(false, true, 2f));
    }

    IEnumerator SetCharacterClamp(bool isMovementLocked, bool isCursorLocked, float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        OnTeleporting?.Invoke(isMovementLocked, isCursorLocked);
    }

    /*---------------------------------------*/

    private void SetCharacterPos()
    {
        Rigidbody playerRb = playerTransform.GetComponent<Rigidbody>();

        playerRb.position = playerTransformPoint.position;
        playerRb.rotation = playerTransformPoint.rotation;

        playerCamera.rotation = playerTransformPoint.rotation;
    }

    /*---------------------------------------*/

    private IEnumerator EnableEmission()
    {
        float duration = 2f;
        float elapsedTime = 0f;

        Material[] materials = new Material[lights.Length];

        for (int i = 0; i < lights.Length; i++)
        {
            materials[i] = lights[i].GetComponent<Renderer>().material;
            materials[i].EnableKeyword("_EMISSION");
        }

        while (elapsedTime < duration)
        {
            float intensity = Mathf.Lerp(0f, 4f, elapsedTime / duration);

            foreach (Material material in materials)
            {
                material.SetColor("_EmissionColor", Color.cyan * intensity);
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        foreach (Material material in materials)
        {
            material.SetColor("_EmissionColor", Color.cyan * 4f);
        }
    }

    private void OpenTeleportEffect()
    {
        teleportEffect.gameObject.SetActive(true);
    }
    #endregion
}
