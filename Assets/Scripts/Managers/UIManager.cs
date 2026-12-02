using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using System;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Interact interact;
    [SerializeField] private PlayerStats playerStats;

    [Header("Canvases")]
    [SerializeField] private Canvas playerUI;
    [SerializeField] private Canvas dynamicUI;
    [SerializeField] private Canvas keypadMenu;

    [Header("Images")]
    [SerializeField] private UnityEngine.UI.Image darkScreen;

    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI interactText;

    [Header("Bars")]
    [SerializeField] private UnityEngine.UI.Slider staminaBar;

    // Events
    public static event Action OnKeypadEvent;

    void OnEnable()
    {
        interact.InteractTextEvent += TurnOnInteractText;
        Keypad.OnOpenKeypadObj += OpenKeyPadMenu;
    }

    void OnDisable()
    {
        interact.InteractTextEvent -= TurnOnInteractText;
        Keypad.OnOpenKeypadObj -= OpenKeyPadMenu;
    }

    private void Start()
    {
        staminaBar.maxValue = 100f;
        staminaBar.minValue = 0f;
    }

    private void Update()
    {
        SetStaminaBar();
        OpenScreen();
    }

    #region ----- Functions -----

    private void TurnOnInteractText(bool isOn)
    {
        interactText.gameObject.SetActive(isOn);
    }

    /*-----------------------------------*/

    private void SetStaminaBar()
    {
        staminaBar.value = playerStats.currentStamina;
    }

    /*-----------------------------------*/

    private void OpenScreen()
    {
        float transitionDuration = 20f;
        Color color = darkScreen.color;
        color.a = Mathf.Lerp(darkScreen.color.a, 0, 1f / transitionDuration);
        darkScreen.color = color;
    }

    /*-----------------------------------*/

    private void OpenKeyPadMenu(bool isKeypadOpen)
    {
        keypadMenu.gameObject.SetActive(isKeypadOpen);
    }

    #endregion


}
