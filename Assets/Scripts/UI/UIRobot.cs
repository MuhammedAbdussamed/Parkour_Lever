using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    private Canvas welcomeScreen;
    private Dictionary<string, Canvas> allCanvases;

    // TextMeshPros
    private TextMeshProUGUI welcomeDialogue;
    private TextMeshProUGUI mainInfoText;

    // Buttons
    private Transform nextButton;
    private Transform previousButton;
    private Transform exitButton;
    
    // Variables
    private bool isOpenedOnce;
    public int currentUiIndex;

    // Events
    public static event Action<bool> OnUIRobotClosed;
    
    void OnEnable()
    {
        UIManager.OnRobotMenuOpened += ToggleDialogue;
    }

    void OnDisable()
    {
        UIManager.OnRobotMenuOpened -= ToggleDialogue;
    }

    void Awake()
    {
        Assigns();
    }

    #region ----- Functions -----

    private void Assigns()
    {
        // Welcome
        welcomeScreen = transform.Find("WelcomeScreen").GetComponent<Canvas>();

        // Main menu
        mainInfo = transform.Find("MainInfoMenu").GetComponent<Canvas>();
        mainInfoText = transform.Find("MainInfoMenu/MainInfoText").GetComponent<TextMeshProUGUI>();

        // Main menu > infos 
        puzzleInfo = transform.Find("PuzzleInfo").GetComponent<Canvas>();
        activationSourceInfo = transform.Find("ActivationSourceInfo").GetComponent<Canvas>();
        activationReceiversInfo = transform.Find("ActivationReceiversInfo").GetComponent<Canvas>();

        // Welcome Dialogue
        welcomeDialogue = transform.Find("WelcomeScreen/WelcomeDialogue").GetComponent<TextMeshProUGUI>();

        // AllCanvases
        allCanvases = new Dictionary<string, Canvas>()
        {
            { "WelcomeScreen", welcomeScreen },
            { "MainInfo", mainInfo },
            { "ActivationSourceInfo", activationSourceInfo },
            { "ActivationReceiversInfo", activationReceiversInfo },
            { "PuzzleInfo", puzzleInfo }
        };

        // Buttons
        nextButton = transform.Find("NextButton");
        previousButton = transform.Find("PreviousButton");
        exitButton = transform.Find("ExitButton");
    }

    /*-----------OpenUI-----------*/

    public void ToggleDialogue(bool isOpen)             // İlk konuşmada welcomeScreeni sonrakilerde main info menüyü aç.
    {
        if (!isOpenedOnce)
        {
            SetActiveCanvas(allCanvases["WelcomeScreen"]);
            OpenDialogue(welcomeDialogue);
            currentUiIndex = 0;
            isOpenedOnce = true;
        }

        else
        {
            SetActiveCanvas(allCanvases["MainInfo"]);
            OpenDialogue(mainInfoText);
            currentUiIndex = 1;
        }
    }

    /*---*/

    private void OpenDialogue(TextMeshProUGUI text) 
    {
        text.gameObject.SetActive(true);
        StartCoroutine(ReadDialogue(text));
    }

    /*---*/

    private void SetActiveCanvas(Canvas currentUI)
    {
        for (int i = 0; i < allCanvases.Count; i++)
        {
            allCanvases.ElementAt(i).Value.gameObject.SetActive(false);
        }

        currentUI.gameObject.SetActive(true);
        HidePassButtons();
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

            Debug.Log(dialogue.maxVisibleCharacters);

            yield return null;
        }

        dialogue.maxVisibleCharacters = letterNumber;

    }

    /*---*/

    private void HidePassButtons()
    {
        if (allCanvases.ElementAt(currentUiIndex).Value == allCanvases["MainInfo"])     // Açk canvas MainİnfoMenu ise
        {
            nextButton.gameObject.SetActive(false);
            previousButton.gameObject.SetActive(false);
        }

        else if(allCanvases.ElementAt(currentUiIndex).Value == allCanvases["ActivationSourceInfo"] ||
            allCanvases.ElementAt(currentUiIndex).Value == allCanvases["ActivationReceiversInfo"] ||
            allCanvases.ElementAt(currentUiIndex).Value == allCanvases["PuzzleInfo"]
            )
        {
            nextButton.gameObject.SetActive(false);
            previousButton.gameObject.SetActive(true);
        }

        else
        {
            nextButton.gameObject.SetActive(true);
            previousButton.gameObject.SetActive(true);
        }
    }

    /*---*/

    public void CloseAll()
    {
        for (int i = 0; i < allCanvases.Count; i++)
        {
            allCanvases.ElementAt(i).Value.gameObject.SetActive(false);
        }

        OnUIRobotClosed?.Invoke(false);
    }

    /*---*/

    public void GoNextCanvas()
    {
        currentUiIndex++;
        SetActiveCanvas(allCanvases.ElementAt(currentUiIndex).Value);
    }

    /**/

    public void GoPreviousCanvas()
    {
        currentUiIndex--;
        SetActiveCanvas(allCanvases.ElementAt(currentUiIndex).Value);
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
