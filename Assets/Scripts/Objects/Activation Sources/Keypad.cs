using System;
using TMPro;
using UnityEngine;

public class Keypad : BaseActivationSource
{
    [Header("Keypad Settings")]
    [SerializeField] public string password;
    private bool isKeypadOpen;

    [Header("Puzzle Showers")]
    [SerializeField] private PuzzleShower puzzleShowers;

    // Childs 
    private GameObject activateLight;

    // Components
    protected Animator keypadAnimator;

    // Events
    public static event Action<bool, Keypad> OnOpenKeypad;
    public static event Action<int> OnSetInput;

    protected void Awake()
    {
        Assigns();
        SetActivateLight(isActive);
    }

    protected void Start()
    {
        PuzzleAnswerToPassword();
    }

    #region ----- Functions -----

    /*--------------Assigns------------*/

    private void Assigns()
    {
        isKeypadOpen = false;
        activateLight = transform.Find("ActivateLight").gameObject;
        keypadAnimator = GetComponent<Animator>();
    }

    /*---*/

    private void PuzzleAnswerToPassword()
    {
        password = puzzleShowers.currentPuzzle.answer;
    }

    /*---------Interact Function--------*/

    public override void InteractFunction()
    {
        OpenKeypad();
    }

    /*---*/

    private void OpenKeypad()
    {
        OnOpenKeypad?.Invoke(!isKeypadOpen, this);
        OnSetInput?.Invoke(password.Length);
        isKeypadOpen = !isKeypadOpen;
    }

    /*--------Activate Functions----------*/

    public override void TurnOn()
    {
        isActive = true;
        InvokePowerEvent();
        CloseForever();
    }
    
    /*---*/

    private void CloseForever()
    {
        if (isActive)
        {
            int layerInt = LayerMask.NameToLayer("Default");
            gameObject.layer = layerInt;
            SetActivateLight(isActive);
        }
    }

    /*---*/

    private void SetActivateLight(bool isKeypadOpen)
    {
        Material lightMaterial = activateLight.GetComponent<MeshRenderer>().material;

        if (!isKeypadOpen)
        {
            lightMaterial.color = Color.red;
        }
        else
        {
            lightMaterial.color = Color.green;
        }
        
    }

    /*---------------------------------*/

    #endregion
}
