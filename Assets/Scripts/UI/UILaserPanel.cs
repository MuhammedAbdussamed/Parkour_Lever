using UnityEngine;

public class UILaserPanel : MonoBehaviour
{
    // UI Objects
    private Button[] buttons;

    void OnEnable()
    {
        UIManager.OnUILaserOpened += OpenLaserMenu;
    }

    void OnDisable()
    {
        UIManager.OnUILaserOpened -= OpenLaserMenu;
    }

    void Awake()
    {
        Debug.Log("UILaserPanel Awake çalıştı!");
        buttons = GetComponentsInChildren<Button>(true);        // Pasif objeleri de dahil et
        Debug.Log($"Found Buttons: {buttons.Length}");
    }

    #region ----- Functions -----

    private void OpenLaserMenu(int laserMachineNumber)
    {
        for (int i = 0; i < laserMachineNumber; i++)
        {
            buttons[i].gameObject.SetActive(true);
        }
    }

    #endregion
}
