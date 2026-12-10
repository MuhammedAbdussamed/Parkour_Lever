using System.Collections;
using TMPro;
using UnityEngine;
using static UnityEditor.Rendering.MaterialUpgrader;

public class UIRobot : MonoBehaviour
{
    // Canvases
    private Canvas mainInfo;
    private Canvas activationSourceInfo;
    private Canvas activationReceiversInfo;
    private Canvas puzzleInfo;

    // TextMeshPros
    private TextMeshProUGUI welcomeDialogue;

    // Variables
    private bool isOpenedOnce;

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

    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    #region ----- Functions -----

    private void Assigns()
    {
        // Main menu
        mainInfo = transform.Find("MainInfoMenu").GetComponent<Canvas>();

        // Main menu > infos 
        puzzleInfo = transform.Find("PuzzleInfo").GetComponent<Canvas>();
        activationSourceInfo = transform.Find("ActivationSourceInfo").GetComponent<Canvas>();
        activationReceiversInfo = transform.Find("ActivationReceiversInfo").GetComponent<Canvas>();

        // Welcome Dialogue
        welcomeDialogue = transform.Find("WelcomeDialogue").GetComponent<TextMeshProUGUI>(); 

    }

    /*-----------OpenUI-----------*/

    private void OpenDialogue()
    {
        if (!isOpenedOnce)
        {
            welcomeDialogue.gameObject.SetActive(true);
            isOpenedOnce = true;
        }
        else
        {
            welcomeDialogue.gameObject.SetActive(false);
            mainInfo.gameObject.SetActive(true);
        }
    }

    /*---*/

    private void ActivateActivationSourcesInfo()
    {

    }   

    /*---*/

    private void ActivateActivationReceiversInfo()
    {

    }

    /*---*/

    private void ActivatePuzzlesInfo()
    {

    }

    /*---*/

    /*
    private IEnumerator TypeText(string dialogue)
    {


        /*
        dialogueText.text = dialogue;
        dialogueText.maxVisibleCharacters = 0;

        for (int i = 0; i < dialogueText.textInfo.characterCount; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;

            yield return new WaitForSeconds(characterDelay);
        }

        typingCoroutine = null;
        */

    #endregion
}
