using UnityEngine;

public class LaserPanel : BaseInteractable
{
    // Ref
    private Button[] buttons;
    private LaserMachine[] laserMachines;
    private LaserMachine currentLaserMachine;

    // Variables
    private bool isPanelOpen;

    protected override void Awake()
    {
        laserMachines = FindObjectsByType<LaserMachine>();
        buttons = GetComponentsInChildren<Button>(true);        // Pasif objeleri de dahil et
        currentLaserMachine = null;
    }

    public override void InteractFunction()
    {
        OpenButtons(!isPanelOpen);
    }

    private void OpenButtons(bool isOpen)
    {
        for(int i = 0; i < laserMachines.Length; i++)
        {
            buttons[i].gameObject.SetActive(isOpen);
        }

        isPanelOpen = isOpen;
    }

    public void ChoiceLaser(int index)
    {
        currentLaserMachine = laserMachines[index];
    }
}
