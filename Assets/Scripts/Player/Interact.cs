using Newtonsoft.Json.Bson;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    [Header("Raycast Layers")]
    [SerializeField] private LayerMask layers;

    [Header("Interactions Stats")]
    [SerializeField] private float objectTurnSpeed;
    private float objectTurnAngle;

    // Script References
    private PlayerStats playerStats;

    // Events
    public event Action<bool> InteractTextEvent;
    public event Action OnInteractAnchored;

    // Variables
    private Collider interactingObject;
    private bool wasInteracting;
    private bool isObjTurnable;
    private bool isRPressed;

    void OnEnable()
    {
        InputManager.OnInteractionEvent += DetectObjectType;
        InputManager.OnTurnObjectEvent += CheckObjTurning;
    }
    
    void OnDisable()
    {
        InputManager.OnInteractionEvent -= DetectObjectType;
        InputManager.OnTurnObjectEvent -= CheckObjTurning;
    }

    void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        objectTurnAngle = 35f;
    }

    void Update()
    {
        interactingObject = SendRaycastToMouse();
        TurnObject(isRPressed);
    }

    #region ----- Functions -----

    private void DetectObjectType()
    {
        CheckObjTag();

        if (interactingObject.TryGetComponent<BaseActivationSource>(out var activetableScript))
        {
            InteractActivetableObjects(activetableScript);
            isObjTurnable = activetableScript.isTurnable;
        }

        else if (interactingObject.TryGetComponent<BaseInteractable>(out BaseInteractable interactableScript))
        {
            interactableScript.InteractFunction();
            isObjTurnable = interactableScript.isTurnable;
        }
    }

    /*------------------------------------------*/

    private void InteractActivetableObjects(BaseActivationSource objectScript)
    {
        if (objectScript.IsActive)
        { objectScript.TurnOff(); }

        else
        { objectScript.TurnOn(); }
    }

    /*------------------------------------------*/

    private void TurnObject(bool isRPressed)
    {
        if (wasInteracting && isObjTurnable && isRPressed)
        {
            Vector3 currentRotation = interactingObject.transform.eulerAngles;

            currentRotation.y = Mathf.MoveTowards(
                currentRotation.y,
                currentRotation.y + objectTurnAngle,
                objectTurnSpeed
                );

            interactingObject.transform.eulerAngles = currentRotation;
        }
    }

    /*------------------------------------------*/

    private void CheckObjTurning(bool isRPressed)
    {
        this.isRPressed = isRPressed;
        Debug.Log(isRPressed);
    }

    /*------------------------------------------*/

    private void CheckObjTag()              // Obje Anchor tagine sahipse karakterin inputunu kapatması için sinyal yolla
    {
        if (interactingObject != null)
        {
            if (interactingObject.CompareTag("Anchored"))
            {
                OnAnchoredFunctions();
            }
            else
            {
                playerStats.isAnchored = false;
            }
        }
        else
        {
            playerStats.isAnchored = false;
            return;
        }
    }

    /*------------------------------------------*/

    private void OnAnchoredFunctions()
    {
        playerStats.isAnchored = !playerStats.isAnchored;
        OnInteractAnchored?.Invoke();
    }

    /*------------------------------------------*/

    private Collider SendRaycastToMouse()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = UnityEngine.Camera.main.ScreenPointToRay(mousePosition);

        RaycastHit hit;

        if(Physics.Raycast(ray,out hit,10f,layers))
        {
            if (!wasInteracting)
            {
                wasInteracting = true;
                InteractTextEvent?.Invoke(true);
                return hit.collider;                    // Çarptı ve etkileşimde değildi. 
            }
            return hit.collider;                        // Çarptı ve etkileşimde 
        }
        else
        {
            if (wasInteracting)
            {
                wasInteracting = false;
                InteractTextEvent?.Invoke(false);
                playerStats.isAnchored = false;
                return null;                            // Çarpmadı ve etkileşimdeydi
            }
            return null;                                // Çarpmadı ve etkileşimde değildi. ( Default durum )
        }
    }

    #endregion
}
