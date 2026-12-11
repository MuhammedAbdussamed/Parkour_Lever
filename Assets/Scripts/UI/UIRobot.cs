using System;
using System.Collections;
using TMPro;
using UnityEngine;
using static UnityEditor.Rendering.MaterialUpgrader;

public class UIRobot : MonoBehaviour
{
    [Header("Script References")]
    [SerializeField] private Robot robotScript;

    [Header("UI Stats")]
    [SerializeField] private float readSpeed;

    // Canvases
    private Canvas mainInfo;
    private Canvas activationSourceInfo;
    private Canvas activationReceiversInfo;
    private Canvas puzzleInfo;

    // TextMeshPros
    private TextMeshProUGUI welcomeDialogue;
    private TextMeshProUGUI mainInfoText;

    // Variables
    private bool isOpenedOnce;
    private int currentVisibleLetter;
    
    void OnEnable()
    {
        UIManager.OnRobotMenuOpened += OpenDialogue;
    }

    void OnDisable()
    {
        UIManager.OnRobotMenuOpened -= OpenDialogue;
    }

    void Awake()
    {
        Assigns();
    }

    #region ----- Functions -----

    private void Assigns()
    {
        // Main menu
        mainInfo = transform.Find("MainInfoMenu").GetComponent<Canvas>();
        mainInfoText = transform.Find("MainInfoMenu/MainInfoText").GetComponent<TextMeshProUGUI>();

        // Main menu > infos 
        puzzleInfo = transform.Find("PuzzleInfo").GetComponent<Canvas>();
        activationSourceInfo = transform.Find("ActivationSourceInfo").GetComponent<Canvas>();
        activationReceiversInfo = transform.Find("ActivationReceiversInfo").GetComponent<Canvas>();

        // Welcome Dialogue
        welcomeDialogue = transform.Find("WelcomeDialogue").GetComponent<TextMeshProUGUI>(); 

    }

    /*-----------OpenUI-----------*/

    private void OpenDialogue(bool isOpen)          // Burada ki bool da kullanilmiyor.
    {
        if (!isOpen)
        {
            CloseAll();
        }

        if (!isOpenedOnce)
        {
            welcomeDialogue.gameObject.SetActive(true);
            isOpenedOnce = true;
            StartCoroutine(ReadDialogue(welcomeDialogue));
        }
        else
        {
            welcomeDialogue.gameObject.SetActive(false);
            ToggleMainInfoMenu(true);
            StartCoroutine(ReadDialogue(mainInfoText));
        }
    }

    /*---*/

    IEnumerator ReadDialogue(TextMeshProUGUI dialogue)
    {
        dialogue.maxVisibleCharacters = 0;
        float timer = 0;

        int letterNumber = dialogue.text.Length;

        while (dialogue.maxVisibleCharacters < letterNumber)
        {
            timer += Time.deltaTime;

            dialogue.maxVisibleCharacters = Mathf.FloorToInt(timer * readSpeed);

            yield return null;
        }

        dialogue.maxVisibleCharacters = letterNumber;

    }

    private void CloseAll()
    {
        mainInfo.gameObject.SetActive(false);
        activationSourceInfo.gameObject.SetActive(false);
        activationReceiversInfo.gameObject.SetActive(false);
        puzzleInfo.gameObject.SetActive(false);
    }

    /*---*/

    private void ToggleMainInfoMenu(bool isOpen)
    {
        mainInfo.gameObject.SetActive(isOpen);
    }

    /*---*/

    public void ActivateActivationSourcesInfo(bool isOpen)
    {
        ToggleMainInfoMenu(false);
        activationSourceInfo.gameObject.SetActive(isOpen);
    }

    /*---*/

    public void ActivateActivationReceiversInfo(bool isOpen)
    {
        ToggleMainInfoMenu(false);
        activationReceiversInfo.gameObject.SetActive(isOpen);
    }

    /*---*/

    public void ActivatePuzzlesInfo(bool isOpen)
    {
        ToggleMainInfoMenu(false);
        puzzleInfo.gameObject.SetActive(isOpen);
    }

    #endregion
}
