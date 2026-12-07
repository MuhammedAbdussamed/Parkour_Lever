using System;
using TMPro;
using UnityEngine;

public class Keypad : BaseActivationSource
{
    [Header("Keypad Settings")]
    [SerializeField] public string password;
    private int passwordLength;
    private bool isKeypadOpen;

    [Header("Puzzle Showers")]
    [SerializeField] private PuzzleShower puzzleShowers;

    // Audio Clips
    private AudioClip correctPassword;
    private AudioClip wrongPassword;

    // Events
    public static event Action<bool, Keypad> OnOpenKeypadObj;
    public static event Action<int> OnSetInput;

    protected override void Awake()
    {
        base.Awake();
        isKeypadOpen = false;
        passwordLength = password.ToString().Length;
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
        OnSetInput?.Invoke(passwordLength);
        OnOpenKeypadObj?.Invoke(!isKeypadOpen, this);
        isKeypadOpen = !isKeypadOpen;
    }

    /*----------------------------------*/

    public override void TurnOn()
    {
        isActive = true;
        InvokePowerEvent();
    }

    /*----------------------------------*/

    private void PuzzleAnswerToPassword()
    {
        password = puzzleShowers.currentPuzzle.answer;
    }

    #endregion
}
