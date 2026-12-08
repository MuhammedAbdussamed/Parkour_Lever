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

    // Events
    public static event Action<bool, Keypad> OnOpenKeypad;
    public static event Action<int> OnSetInput;

    protected override void Awake()
    {
        base.Awake();
        isKeypadOpen = false;
        activateLight = transform.Find("ActivateLight").gameObject;

        SetActivateLight(false);
    }

    protected void Start()
    {
        PuzzleAnswerToPassword();
    }

    #region ----- Functions -----

    /*-------------Interact Function------------*/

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

    /*----------------------------------*/

    public override void TurnOn()
    {
        isActive = true;
        InvokePowerEvent();
        CloseForever();
    }

    /*----------------------------------*/

    private void PuzzleAnswerToPassword()
    {
        password = puzzleShowers.currentPuzzle.answer;
    }

    /*---------------------------------*/

    private void CloseForever()
    {
        if (isActive)
        {
            int layerInt = LayerMask.NameToLayer("Default");
            gameObject.layer = layerInt;
            SetActivateLight(true);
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
