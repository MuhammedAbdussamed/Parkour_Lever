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
    [SerializeField] private TMP_InputField inputField;

    [Header("Bars")]
    [SerializeField] private UnityEngine.UI.Slider staminaBar;

    [Header("Audios")]
    [SerializeField] private AudioClip correctPassSound;
    [SerializeField] private AudioClip wrongPassSound;

    // Components
    private Keypad currentKeypad;
    private Animator uiAnim;
    private AudioSource uiSounds;

    // Events
    public static event Action OnKeypadEvent;
    public static event Action OnKeypadCloseEvent;

    void OnEnable()
    {
        interact.InteractTextEvent += TurnOnInteractText;
        Keypad.OnOpenKeypadObj += OpenKeyPadMenu;
        Keypad.OnSetInput += SetInput;
    }

    void OnDisable()
    {
        interact.InteractTextEvent -= TurnOnInteractText;
        Keypad.OnOpenKeypadObj -= OpenKeyPadMenu;
        Keypad.OnSetInput -= SetInput;
    }

    private void Awake()
    {
        uiAnim = GetComponent<Animator>();
        uiSounds = GetComponent<AudioSource>();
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

    /*-------------Interact-------------*/

    private void TurnOnInteractText(bool isOn)
    {
        interactText.gameObject.SetActive(isOn);
    }

    /*----------------------------------*/

    private void SetStaminaBar()
    {
        staminaBar.value = playerStats.currentStamina;
    }

    /*-------------Opening--------------*/

    private void OpenScreen()
    {
        float transitionDuration = 20f;
        Color color = darkScreen.color;
        color.a = Mathf.Lerp(darkScreen.color.a, 0, 1f / transitionDuration);
        darkScreen.color = color;
    }

    /*----------OnKeypadOpen-----------*/

    private void OpenKeyPadMenu(bool isKeypadOpen, Keypad keypad)
    {
        SetMenus(!isKeypadOpen);

        if (isKeypadOpen)
        {
            EventSystem.current.SetSelectedGameObject(inputField.gameObject);   // Seçili nesne yaparak input alanına yazı yazabilmeyi sağlar
            inputField.ActivateInputField();                                    // Input alanını aktif hale getirir ve yazı yazabilmeyi sağlar
            currentKeypad = keypad;
        }
        else
        {
            currentKeypad = null;
        }
    }

    /*---*/

    private void SetInput(int passwordLength, Keypad.InputType inputType)
    {
        inputField.characterLimit = passwordLength;

        if (inputType == Keypad.InputType.Integer)
        {
            inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
        }
        else if (inputType == Keypad.InputType.String)
        {
            inputField.contentType = TMP_InputField.ContentType.Standard;
        }
    }

    /*---*/

    public void CheckPassword()
    {
        if (int.TryParse(inputField.text,out int result)) 
        {
            if (result == currentKeypad.password)
            {
                StartCoroutine(CloseKeypadRituel());
                return;
            }
            else
            {
                PasswordFailedAnim();
            }
        }
        else
        {
            Debug.Log("Lütfen geçerli bir sayı giriniz.");
        }

        ResetOnFail();
    }

    /*---------------------------------*/

    IEnumerator CloseKeypadRituel()
    {
        currentKeypad.TurnOn();
        SuccesfullAccessAnim();
        yield return new WaitForSeconds(1f);
        OnKeypadCloseEvent?.Invoke();
        SetMenus(true);
    }

    /*---------------------------------*/

    private void SuccesfullAccessAnim()
    {
        uiAnim.SetTrigger("OnSuccess");
    }

    /*---------------------------------*/

    private void ResetOnFail()
    {
        inputField.text = string.Empty;
        inputField.ActivateInputField();
    }

    /*---------------------------------*/

    private void PasswordFailedAnim()
    {
        uiAnim.SetTrigger("OnFail");
    }

    /*---------------------------------*/

    private void SetMenus(bool isOn)            // true --> PlayerUI açık || false --> KeypadMenu açık
    {
        playerUI.gameObject.SetActive(isOn);
        dynamicUI.gameObject.SetActive(isOn);
        keypadMenu.gameObject.SetActive(!isOn);
    }

    /*---------------------------------*/

    public void PlayCorrectPasswordSound()
    {
        uiSounds.PlayOneShot(correctPassSound);
    }

    /*---*/

    public void PlayWrongPasswordSound()
    {
        uiSounds.PlayOneShot(wrongPassSound);
    }


    #endregion


}
