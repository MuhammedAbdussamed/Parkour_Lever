using UnityEngine;

public class UILaserPanel : MonoBehaviour
{
    // UI Objects
    private Transform[] buttons;

    void OnEnable()
    {
        UIManager.OnLaserMenuOpened += OpenLaserMenu;
    }

    void OnDisable()
    {
        UIManager.OnLaserMenuOpened -= OpenLaserMenu;
    }

    #region ----- Functions -----

    private void OpenLaserMenu(int laserMachineNumber)
    {
        AssignButtons(laserMachineNumber);

        for (int i = 0; i < laserMachineNumber; i++)
        {
            buttons[i].gameObject.SetActive(true);
        }
    }

    private void AssignButtons(int laserMachineNumber)
    {
        buttons = new Transform[laserMachineNumber];

        for (int i = 0; i < laserMachineNumber; i++)
        {
            buttons[i] = transform.Find("Button" + i);
        }
    }

   

    #endregion
}
