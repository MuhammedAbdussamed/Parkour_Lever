using System;
using TMPro;
using UnityEngine;

public class Keypad : BaseActivationSource
{
    [Header("Keypad Settings")]
    [SerializeField] private InputType inputType;
    [SerializeField] public string password;
    private int passwordLength;
    private bool isKeypadOpen;

    // Audio Clips
    private AudioClip correctPassword;
    private AudioClip wrongPassword;

    // Events
    public static event Action<bool, Keypad> OnOpenKeypadObj;
    public static event Action<int,InputType> OnSetInput;

    protected override void Awake()
    {
        base.Awake();
        isKeypadOpen = false;
        passwordLength = password.ToString().Length;
    }

    public override void InteractFunction()
    {
        OpenKeypad();
    }

    private void OpenKeypad()
    {
        OnSetInput?.Invoke(passwordLength, inputType);
        OnOpenKeypadObj?.Invoke(!isKeypadOpen, this);
        isKeypadOpen = !isKeypadOpen;
    }

    public override void TurnOn()
    {
        isActive = true;
        InvokePowerEvent();
    }

    void SetPasswordType()
    {
        if()
    }

    public enum InputType
    {
        Integer,
        String
    }

    
}
