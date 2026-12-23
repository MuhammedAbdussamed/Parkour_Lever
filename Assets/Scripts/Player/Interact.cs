using Newtonsoft.Json.Bson;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    [Header("Raycast Layers")]
    [SerializeField] private LayerMask layers;

    // Script References
    private PlayerStats playerStats;

    // Events
    public event Action<bool> InteractTextEvent;
    public event Action<bool> OnInteractAnchored;

    // Variables
    private Collider interactingObject;
    private bool wasInteracting;
    private bool isRPressed;

    void OnEnable()
    {
        InputManager.OnInteractionEvent += TakeObjectScript;
        InputManager.OnTurnObjectEvent += TurnBool;
        UIKeypad.OnKeypadClosing += SetCharacterDefaultState;
    }

    void OnDisable()
    {
        InputManager.OnInteractionEvent -= TakeObjectScript;
        InputManager.OnTurnObjectEvent -= TurnBool;
        UIKeypad.OnKeypadClosing -= SetCharacterDefaultState;
    }

    void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        interactingObject = SendRaycastToMouse();
    }

    void FixedUpdate()
    {
        TurnInteractingObject(isRPressed);
    }

    #region ----- Functions -----

    private void SetCharacterDefaultState()
    { 
        interactingObject = null;
        playerStats.isAnchored = false;
        
    }

    /*-----------------------------------------*/

    private void TakeObjectScript()
    {
        if (interactingObject == null) 
        { return; }

        CheckObjTag();

        if (interactingObject.TryGetComponent<BaseInteractable>(out var interactableScript))
        {
            interactableScript.InteractFunction();
        }
    }

    /*------------------------------------------*/

    private void TurnBool(bool isRPressed)
    {
        this.isRPressed = isRPressed;
    }

    /*------------------------------------------*/

    private void TurnInteractingObject(bool isRPressed)
    {
        if (!isRPressed || interactingObject == null) { return; }

        if (interactingObject.TryGetComponent<TurnObject>(out var turningScript))
        {
            turningScript.TurnTheObject();
        }
        else
        {
            Debug.Log("Bu objeyi döndüremezsiniz.");
        }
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

    private Collider SendRaycastToMouse()
    {
        if(playerStats.isAnchored)
        { return null; }

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = UnityEngine.Camera.main.ScreenPointToRay(mousePosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 10f, layers))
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

    #region ----- Events -----

    private void OnAnchoredFunctions()
    {
        playerStats.isAnchored = !playerStats.isAnchored;
        OnInteractAnchored?.Invoke(!playerStats.isAnchored);
    }

    /*---*/

    #endregion

}
