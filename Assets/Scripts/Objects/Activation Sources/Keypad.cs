using System;
using TMPro;
using UnityEngine;

public class Keypad : BaseActivationSource
{
    private GameObject keypadCanvas;
    private bool isKeypadOpen;

    // Events
    public static event Action<bool> OnOpenKeypadObj;

    void Awake()
    {
        keypadCanvas = GameObject.FindWithTag("KeypadCanvas");
        keypadCanvas.gameObject.SetActive(false);
        isKeypadOpen = false;
    }

    public override void InteractFunction()
    {
        OpenKeypad();
    }

    private void OpenKeypad()
    {
        OnOpenKeypadObj?.Invoke(!isKeypadOpen);
        isKeypadOpen = !isKeypadOpen;
    }
}
