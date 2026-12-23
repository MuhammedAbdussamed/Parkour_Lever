using System;
using UnityEngine;

public class LaserPanel : BaseInteractable
{
    // Ref
    [Header("Laser Machines")]
    [SerializeField] private LaserMachine[] laserMachines;
    private LaserMachine currentLaserMachine;

    // Events
    public static event Action<int> OnLaserMenuOpen;
    public static event Action OnLaserSelected;

    public override void InteractFunction()
    {
        OnLaserMenuOpen?.Invoke(laserMachines.Length);
    }

    public void SelectLaserMachine(int index)
    {
        for (int i = 0; i < laserMachines.Length; i++)
        {
            laserMachines[i].isSelected = false;
        }

        currentLaserMachine = laserMachines[index];

        currentLaserMachine.isSelected = true;

        OnLaserSelected?.Invoke();

        currentLaserMachine.ActivateCamera();
    }
}
