using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class UIPlayer : MonoBehaviour
{
    [Header("Script References")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Interact interactScp;

    // Bars
    private UnityEngine.UI.Slider staminaBar;

    // Images
    private UnityEngine.UI.Image openingDarkScreen;

    // TextMeshPro
    private TextMeshProUGUI interactText;

    void OnEnable()
    {
        interactScp.InteractTextEvent += TurnOnInteractText;
    }

    void OnDisable()
    {
        interactScp.InteractTextEvent -= TurnOnInteractText;
    }

    void Awake()
    {
        AssignObjects();
        staminaBar.minValue = 0f;
        staminaBar.maxValue = playerStats.maxStamina;
    }

    void Start()
    {
        
    }

    void Update()
    {
        SetStaminaBar();
        OpenScreen();
    }

    #region ----- Functions -----

    /*---------Character Stats----------*/

    private void SetStaminaBar()
    {
        staminaBar.value = playerStats.currentStamina;
    }

    /*-------------Opening--------------*/

    private void OpenScreen()
    {
        float transitionDuration = 20f;
        Color color = openingDarkScreen.color;
        color.a = Mathf.Lerp(openingDarkScreen.color.a, 0, 1f / transitionDuration);
        openingDarkScreen.color = color;
    }

    /*-------------Assigns--------------*/

    private void AssignObjects()        // Bu script childlar değiştiğinde güncellenmelidir !!!
    {
        staminaBar = transform.Find("DynamicPlayerUI/StaminaBar").GetComponent<UnityEngine.UI.Slider>();
        
        openingDarkScreen = transform.Find("DynamicPlayerUI/OpeningDarkScreen").GetComponent<UnityEngine.UI.Image>();

        interactText = transform.Find("DynamicPlayerUI/InteractText").GetComponent<TextMeshProUGUI>();
    }

    /*-------------Interact-------------*/

    private void TurnOnInteractText(bool isOn)
    {
        interactText.gameObject.SetActive(isOn);
    }

    #endregion
}
