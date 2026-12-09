using System.Collections;
using UnityEngine;
using static UnityEditor.Rendering.MaterialUpgrader;

public class UIRobot : MonoBehaviour
{
    // Canvases
    private Canvas mainInfo;
    private Canvas activationSourceInfo;
    private Canvas activationReceiversInfo;
    private Canvas puzzleInfo;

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
        mainInfo = transform.Find("MainInfoMenu").GetComponent<Canvas>();
        activationSourceInfo = transform.Find("ActivationSourcesInfo").GetComponent<Canvas>();
        activationReceiversInfo = transform.Find("ActivationReceiversInfo").GetComponent<Canvas>();
        puzzleInfo = transform.Find("PuzzleInfo").GetComponent<Canvas>();
    }

    private void OpenActivationSourcesInfo()
    {

    }

    private void OpenActivationReceiversInfo()
    {

    }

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
