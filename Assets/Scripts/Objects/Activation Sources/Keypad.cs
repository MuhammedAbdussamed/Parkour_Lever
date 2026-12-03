using System;
using TMPro;
using UnityEngine;

public class Keypad : BaseActivationSource
{
    [SerializeField] public int password;
    private int passwordLength;
    private bool isKeypadOpen;

    // Audio Clips
    private AudioClip correctPassword;
    private AudioClip wrongPassword;

    // Events
    public static event Action<bool, Keypad> OnOpenKeypadObj;
    public static event Action<int> OnSetInputLength;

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
        OnOpenKeypadObj?.Invoke(!isKeypadOpen, this);
        OnSetInputLength?.Invoke(passwordLength);
        isKeypadOpen = !isKeypadOpen;
    }

    public override void TurnOn()
    {
        isActive = true;
        InvokePowerEvent();
    }

    
}
