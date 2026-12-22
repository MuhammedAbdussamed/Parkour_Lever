using System;
using UnityEngine;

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

    // Menu Opening Events
    public static event Action<Keypad, int> OnKeypadMenuOpened;
    public static event Action<int> OnLaserMenuOpened;
    public static event Action OnRobotMenuToggled;

    // Other Events
    public static event Action<bool,bool> OnMenusToggled;

    void OnEnable()
    {
        Keypad.OnOpenKeypad += OpenKeypadMenu;
        UIKeypad.OnKeypadClosing += CloseKeypadMenu;

        LaserPanel.OnLaserMenuOpen += OpenLaserPanelMenu;
        LaserPanel.OnLaserSelected += OpenLaserPOV;

        Robot.OnRobotInteracted += OpenRobotMenu;
        UIRobot.OnUIRobotClosed += CloseRobotMenu;

        InputManager.OnCloseLaserPOV += CloseLaserPOV;
    }

    void OnDisable()
    {
        Keypad.OnOpenKeypad -= OpenKeypadMenu;
        UIKeypad.OnKeypadClosing -= CloseKeypadMenu;

        LaserPanel.OnLaserMenuOpen -= OpenLaserPanelMenu;
        LaserPanel.OnLaserSelected -= OpenLaserPOV;

        Robot.OnRobotInteracted -= OpenRobotMenu;
        UIRobot.OnUIRobotClosed -= CloseRobotMenu;

        InputManager.OnCloseLaserPOV += CloseLaserPOV;
    }

    private void Awake()
    {
        uiAnim = GetComponent<Animator>();
        uiSounds = GetComponent<AudioSource>();
    }

    #region ----- Functions -----

    /*-------------RobotMenu-------------*/

    private void OpenRobotMenu()  // Robot NPCnin konuşma menüsünü açar ve kapatir
    {
        robotMenu.gameObject.SetActive(true);

        OnRobotMenuToggled?.Invoke();

        OnMenusToggled?.Invoke(true, false);          // true menünün açildiğini gösterir ve karakteri kitler

        SetPlayerUI(false);
    }

    /*---*/

    public void CloseRobotMenu()
    {
        robotMenu.gameObject.SetActive(false);

        OnMenusToggled?.Invoke(false, true);

        SetPlayerUI(true);
    }

    /*-------------LaserMenu-------------*/

    private void OpenLaserPanelMenu(int buttonNumber)        // Laser paneli menüsünü açar
    {
        laserMenu.gameObject.SetActive(true);

        OnLaserMenuOpened?.Invoke(buttonNumber);

        OnMenusToggled?.Invoke(true, false);
    }

    /*---*/

    public void CloseLaserPanelMenu()
    {
        laserMenu.gameObject.SetActive(false);

        OnMenusToggled?.Invoke(false, true);
    }

    /*---*/

    private void OpenLaserPOV()
    {
        laserMenu.gameObject.SetActive(false);

        OnMenusToggled?.Invoke(true, true);

        SetPlayerUI(false);
    }

    /*---*/

    private void CloseLaserPOV()
    {
        OnMenusToggled?.Invoke(true, false);        // Karakter sabit mi? Mouse kilitli mi ?

        laserMenu.gameObject.SetActive(true);
    }

    /*----------KeypadMenu-----------*/

    private void OpenKeypadMenu(Keypad keypad, int passLength)    // Keypad menüsünü ayarlar
    {
        SetPlayerUI(true);
        keypadMenu.gameObject.SetActive(true);
        OnKeypadMenuOpened?.Invoke(keypad, passLength);           // Menüyü bu parametrelerle aç
        OnMenusToggled?.Invoke(true, false);                                               
    }

    /*---*/

    private void CloseKeypadMenu()
    {
        keypadMenu.gameObject.SetActive(false);
        OnMenusToggled?.Invoke(false, true);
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
