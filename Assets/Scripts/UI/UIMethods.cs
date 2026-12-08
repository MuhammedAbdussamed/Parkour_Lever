using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMethods : MonoBehaviour
{
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject levelMenu;

    public void LoadLevelMenu(bool isOpening)
    {
        levelMenu.SetActive(isOpening);
    }

    public void LoadLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }

    public void SetOptionsMenu(bool isOpening)
    {
        optionsMenu.SetActive(isOpening);
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan çıkılıyor...");
        Application.Quit();
        
    }
}
