using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEditor.Rendering.MaterialUpgrader;

public class UIRobot : MonoBehaviour
{
    [Header("Script References")]
    [SerializeField] private Robot robotScript;

    [Header("UI Stats")]
    [SerializeField] private float readSpeed;

    // Canvases
    private Canvas infoMenu;
    private Canvas activationSourceInfo;
    private Canvas activationReceiversInfo;
    private Canvas puzzleInfo;
    private Canvas welcomeScreen;
    private Dictionary<string, Canvas> allCanvases;

    // TextMeshPros
    private TextMeshProUGUI welcomeDialogue;
    private TextMeshProUGUI infoMenuText;
    private TextMeshProUGUI actSourceInfoText;
    private TextMeshProUGUI actReceiversInfoText;
    private TextMeshProUGUI puzzleInfoText;

    // Buttons
    private Transform nextButton;
    private Transform previousButton;
    
    // Variables
    private bool isOpenedOnce;
    private int currentUiIndex;
    private TextMeshProUGUI currentText;
    private Coroutine readingCoroutine;

    // Events
    public static event Action<bool, bool> OnUIRobotClosed;     // 2. boolun bir önemi yok
    
    void OnEnable()
    {
        UIManager.OnRobotMenuToggled += ToggleDialogue;
    }

    void OnDisable()
    {
        UIManager.OnRobotMenuToggled -= ToggleDialogue;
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
        infoMenu = transform.Find("InfoMenu").GetComponent<Canvas>();
        infoMenuText = transform.Find("InfoMenu/MainInfoText").GetComponent<TextMeshProUGUI>();

        // Main menu > infos 
        puzzleInfo = transform.Find("PuzzleInfoMenu").GetComponent<Canvas>();
        activationSourceInfo = transform.Find("ActivationSourceInfoMenu").GetComponent<Canvas>();
        activationReceiversInfo = transform.Find("ActivationReceiversInfoMenu").GetComponent<Canvas>();

        // Dialogues
        welcomeDialogue = transform.Find("WelcomeScreen/WelcomeDialogue").GetComponent<TextMeshProUGUI>();
        actSourceInfoText = transform.Find("ActivationSourceInfoMenu/ActSourceInfo").GetComponent<TextMeshProUGUI>();
        actReceiversInfoText = transform.Find("ActivationReceiversInfoMenu/ActReceiversInfo").GetComponent<TextMeshProUGUI>();
        puzzleInfoText = transform.Find("PuzzleInfoMenu/PuzzleInfo").GetComponent<TextMeshProUGUI>();

        // AllCanvases
        allCanvases = new Dictionary<string, Canvas>()
        {
            { "WelcomeScreen", welcomeScreen },
            { "InfoMenu", infoMenu },
            { "ActivationSourceInfo", activationSourceInfo },
            { "ActivationReceiversInfo", activationReceiversInfo },
            { "PuzzleInfo", puzzleInfo }
        };

        // Buttons
        nextButton = transform.Find("NextButton");
        previousButton = transform.Find("PreviousButton");
    }

    /*-----------OpenUI-----------*/

    public void ToggleDialogue(bool isOpen)
    {
        if(!isOpen)
        { return; }

        if (!isOpenedOnce)
        {
            currentUiIndex = 0;
            SetActiveCanvas(allCanvases["WelcomeScreen"]);
            isOpenedOnce = true;
        }
        else
        {
            currentUiIndex = 1;
            SetActiveCanvas(allCanvases["InfoMenu"]);
        }
    }

    /*---*/

    private void SetActiveCanvas(Canvas currentUI)
    {
        if (readingCoroutine != null)
            StopCoroutine(readingCoroutine);

        for (int i = 0; i < allCanvases.Count; i++)
        {
            allCanvases.ElementAt(i).Value.gameObject.SetActive(false);
        }

        currentUI.gameObject.SetActive(true);

        HidePassButtons();

        readingCoroutine = StartCoroutine(ReadDialogue());
    }

    /*---*/

    IEnumerator ReadDialogue()
    {
        SetCurrentReadingDialogue();

        currentText.gameObject.SetActive(true);

        currentText.ForceMeshUpdate();

        currentText.maxVisibleCharacters = 0;

        float timer = 0;
        int letterNumber = currentText.textInfo.characterCount;

        robotScript.SwitchAnimState(Robot.RobotState.Talking);

        while (currentText.maxVisibleCharacters < letterNumber)
        {
            timer += Time.deltaTime;

            currentText.maxVisibleCharacters = Mathf.FloorToInt(timer * readSpeed);

            yield return null;
        }

        robotScript.SwitchAnimState(Robot.RobotState.DialogueWaiting);
        currentText.maxVisibleCharacters = letterNumber;
    }

    /*---*/

    private void SetCurrentReadingDialogue()
    {
        switch (allCanvases.ElementAt(currentUiIndex).Key)
        {
            case "WelcomeScreen":
                currentText = welcomeDialogue;
                break;

            case "InfoMenu":
                currentText = infoMenuText;
                break;

            case "ActivationSourceInfo":
                currentText = actSourceInfoText;
                break;

            case "ActivationReceiversInfo":
                currentText = actReceiversInfoText;
                break;

            case "PuzzleInfo":
                currentText = puzzleInfoText;
                break;
        }
    }

    /*---*/

    private void HidePassButtons()
    {
        if (allCanvases.ElementAt(currentUiIndex).Value == allCanvases["WelcomeScreen"])
        {
            nextButton.gameObject.SetActive(true);
            previousButton.gameObject.SetActive(false);
        }

        else if (allCanvases.ElementAt(currentUiIndex).Value == allCanvases["InfoMenu"])     // Açk canvas MainİnfoMenu ise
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

    public void ExitAll()
    {
        for (int i = 0; i < allCanvases.Count; i++)
        {
            allCanvases.ElementAt(i).Value.gameObject.SetActive(false);
        }

        EventSystem.current.SetSelectedGameObject(null);
        robotScript.SwitchAnimState(Robot.RobotState.Idle);
        OnUIRobotClosed?.Invoke(false,false);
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
        currentUiIndex = 1;
        SetActiveCanvas(allCanvases.ElementAt(currentUiIndex).Value);
    }

    /*---*/

    public void ActivateActivationSourcesInfo(bool isOpen)
    {
        currentUiIndex = allCanvases.Keys.ToList().IndexOf("ActivationSourceInfo");
        SetActiveCanvas(activationSourceInfo);
    }

    public void ActivateActivationReceiversInfo(bool isOpen)
    {
        currentUiIndex = allCanvases.Keys.ToList().IndexOf("ActivationReceiversInfo");
        SetActiveCanvas(activationReceiversInfo);
    }

    public void ActivatePuzzlesInfo(bool isOpen)
    {
        currentUiIndex = allCanvases.Keys.ToList().IndexOf("PuzzleInfo");
        SetActiveCanvas(puzzleInfo);
    }

    #endregion
}
