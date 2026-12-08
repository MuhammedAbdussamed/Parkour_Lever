using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIKeypad : MonoBehaviour
{
    [Header("UI Audio")]
    [SerializeField] private UIAudios uiAudio;

    // Components
    private Animator keypadAnimator;
    private AudioSource keypadAudio;

    // Keypad
    private Keypad currentKeypad;

    // TextMeshPro
    private TMP_InputField inputField;

    // Events
    public static event Action OnKeypadCloseEvent;

    void OnEnable()
    {
        UIManager.OnUIKeypadOpened += OpenKeypadMenu;
        Keypad.OnSetInput += SetInputLength;
    }

    void OnDisable()
    {
        UIManager.OnUIKeypadOpened -= OpenKeypadMenu;
        Keypad.OnSetInput -= SetInputLength;
    }

    void Awake()
    {
        Assigns();
    }

    #region ----- Functions -----

    /*----------Assigns----------*/

    private void Assigns()
    {
        // Component Assigns
        keypadAnimator = GetComponent<Animator>();
        keypadAudio = GetComponent<AudioSource>();

        // Object Assigns
        inputField = transform.Find("PlayerInputText").GetComponent<TMP_InputField>();
    }

    /*--------KeypadMenu--------*/

    private void OpenKeypadMenu(bool isKeypadOpen, Keypad keypad)
    {
        if (isKeypadOpen)
        {
            EventSystem.current.SetSelectedGameObject(inputField.gameObject);   // Seçili nesne yaparak input alanına yazı yazabilmeyi sağlar
            inputField.ActivateInputField();                                    // Input alanını aktif hale getirir ve yazı yazabilmeyi sağlar
            currentKeypad = keypad;
        }
        else
        { currentKeypad = null; }
    }

    /*---*/

    IEnumerator CloseKeypadRituel()
    {
        currentKeypad.TurnOn();
        PasswordCorrectAnim();
        uiAudio.PlayCorrectPasswordSound();

        yield return new WaitForSeconds(1f);                // Animasyon devreye girdikten sonra 1 saniye bekle ve keypadi öyle kapat ki oyuncu ne olduğunu görsün

        OnKeypadCloseEvent?.Invoke();
    }

    /*---------Password--------*/

    private void SetInputLength(int passwordLength)
    {
        inputField.characterLimit = passwordLength;
    }

    /*---*/

    public void CheckPassword()
    {
        string result = inputField.text.ToLower();

        if (result == null || result == string.Empty)       // Şifre boş ise returnle
        { return; }

        if (result == currentKeypad.password.ToLower())     // Şifre doğru ise
        {
            StartCoroutine(CloseKeypadRituel());            // Keypad menüsünü kapatır ve puzzle'ı açar
            return;
        }
        else                                                // Şifre yanlış ise
        {
            PasswordFailedAnim();                           // Şifre yanlış animasyonunu oynatır
            ResetOnFail();                                  // Input alanını resetler ve tekrar yazabilmeyi sağlar
        }
    }

    /*---*/

    private void ResetOnFail()
    {
        uiAudio.PlayWrongPasswordSound();
        inputField.text = string.Empty;
        inputField.ActivateInputField();
    }

    /*-------PasswordAnim------*/

    private void PasswordCorrectAnim()
    {
        keypadAnimator.SetTrigger("OnSuccess");
    }
    
    /*---*/

    private void PasswordFailedAnim()
    {
        keypadAnimator.SetTrigger("OnFail");
    }

    #endregion
}
