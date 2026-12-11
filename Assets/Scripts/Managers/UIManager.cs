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
    [SerializeField] private Canvas robotMenu;

    // Components
    private Animator uiAnim;
    private AudioSource uiSounds;

    // Events
    public static event Action<bool, Keypad> OnUIKeypadOpened;
    public static event Action<int> OnUILaserOpened;
    public static event Action<bool> OnRobotMenuOpened;

    void OnEnable()
    {
        Keypad.OnOpenKeypad += OpenUIKeypad;
        UIKeypad.OnKeypadCloseEvent += CloseUIKeypad;
        LaserPanel.OnLaserMenuOpen += OpenUILaser;
        Robot.OnRobotInteracted += OpenRobotMenu;
    }

    void OnDisable()
    {
        Keypad.OnOpenKeypad -= OpenUIKeypad;
        UIKeypad.OnKeypadCloseEvent -= CloseUIKeypad;
        LaserPanel.OnLaserMenuOpen -= OpenUILaser;
        Robot.OnRobotInteracted -= OpenRobotMenu;
    }

    private void Awake()
    {
        uiAnim = GetComponent<Animator>();
        uiSounds = GetComponent<AudioSource>();
    }

    #region ----- Functions -----

    /*-------------RobotMenu-------------*/

    private void OpenRobotMenu(bool isOpen,bool isTalkedOnce)
    {
        if (isOpen)
        {
            robotMenu.gameObject.SetActive(isOpen);
            OnRobotMenuOpened?.Invoke(isOpen);
            SetPlayerUI(!isOpen);
        }
        else
        {
            OnRobotMenuOpened?.Invoke(isOpen);
            robotMenu.gameObject.SetActive(isOpen);
            SetPlayerUI(!isOpen);
        }
    }

    /*-------------LaserMenu-------------*/

    private void OpenUILaser(int buttonNumber)
    {
        laserMenu.gameObject.SetActive(true);
        OnUILaserOpened?.Invoke(buttonNumber);
    }

    /*---*/

    public void CloseUILaser()
    {
        laserMenu.gameObject.SetActive(false);
    }

    /*----------OnKeypadFunct-----------*/

    private void OpenUIKeypad(bool isOpen, Keypad keypad)
    {
        SetPlayerUI(false);
        keypadMenu.gameObject.SetActive(true);

        Debug.Log("UIManager event tetikleniyor");
        OnUIKeypadOpened?.Invoke(isOpen, keypad);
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
