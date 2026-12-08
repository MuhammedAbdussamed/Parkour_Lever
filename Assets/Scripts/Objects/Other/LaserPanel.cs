using System;
using UnityEngine;

public class LaserPanel : BaseInteractable
{
    // Ref
    private LaserMachine[] laserMachines;
    private LaserMachine currentLaserMachine;

    

    // Events
    public static event Action<int> OnLaserMenuOpen;

    // Variables
    private bool isPanelOpen;

    protected void Awake()
    {
        laserMachines = FindObjectsByType<LaserMachine>(
        FindObjectsInactive.Include
        );

        currentLaserMachine = null;

        isPanelOpen = false;
    }

    public override void InteractFunction()
    {
        OnLaserMenuOpen?.Invoke(laserMachines.Length);
        isPanelOpen = !isPanelOpen;
    }

    public void ChoiceLaser(int index)
    {
        currentLaserMachine = laserMachines[index];
    }
}
