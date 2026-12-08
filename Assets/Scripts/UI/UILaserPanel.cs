using UnityEngine;

public class UILaserPanel : MonoBehaviour
{
    // UI Objects
    private Button[] buttons;

    void OnEnable()
    {

    }

    void OnDisable()
    {

    }

    void Awake()
    {
        buttons = GetComponentsInChildren<Button>(true);        // Pasif objeleri de dahil et
    }

    void Update()
    {
        
    }

    #region ----- Functions -----

    private void OpenLaserMenu(int laserMachineNumber)
    {
        this.gameObject.SetActive(true);

        for (int i = 0; i < laserMachineNumber; i++)
        {
            buttons[i].gameObject.SetActive(true);
        }
    }

    #endregion
}
