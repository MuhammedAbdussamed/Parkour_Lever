using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class UIManager : MonoBehaviour
{

    [Header("Canvases")]
    [SerializeField] private Canvas playerUI;
    [SerializeField] private Canvas dynamicUI;
    [SerializeField] private Canvas keypadMenu;
    [SerializeField] private Canvas laserMenu;

    // Components
    private Animator uiAnim;
    private AudioSource uiSounds;

    // Events
    public static event Action<bool, Keypad> OnUIKeypadOpened;
    
    void OnEnable()
    {
        Keypad.OnOpenKeypad += OpenKeypadMenu;
        UIKeypad.OnKeypadCloseEvent += CloseUIKeypad;
    }

    void OnDisable()
    {
        Keypad.OnOpenKeypad -= OpenKeypadMenu;
        UIKeypad.OnKeypadCloseEvent -= CloseUIKeypad;
    }

    private void Awake()
    {
        uiAnim = GetComponent<Animator>();
        uiSounds = GetComponent<AudioSource>();
    }

    #region ----- Functions -----

    public void CloseLaserMenu()
    {
        laserMenu.gameObject.SetActive(false);
    }

    /*----------OnKeypadFunct-----------*/

    private void OpenKeypadMenu(bool isOpen, Keypad keypad)
    {
        SetPlayerUI(false);
        OpenUIKeypad();

        Debug.Log("UIManager event tetikleniyor");
        OnUIKeypadOpened?.Invoke(isOpen, keypad);
    }

    /*---*/

    private void OpenUIKeypad()
    {
        keypadMenu.gameObject.SetActive(true);
    }

    /*---*/

    private void CloseUIKeypad()
    {
        keypadMenu.gameObject.SetActive(false);
        SetPlayerUI(true);
    }

    /*-----------PlayerUI-----------*/

    private void SetPlayerUI(bool isOpen)            // true --> PlayerUI açık || false --> KeypadMenu açık
    {
        playerUI.gameObject.SetActive(isOpen);
        dynamicUI.gameObject.SetActive(isOpen);
    }

    #endregion
}
