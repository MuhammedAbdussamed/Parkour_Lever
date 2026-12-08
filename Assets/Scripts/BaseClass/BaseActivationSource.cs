using System;
using UnityEngine;

public abstract class BaseActivationSource : BaseInteractable
{
    public bool isActive;

    public bool IsActive => isActive;

    public event Action OnPowerEvent;

    #region ----- Functions -----

    public virtual void TurnOn()
    {
        SetActivateState(true);
    }

    /*-----------------------------------*/

    public virtual void TurnOff() 
    {
        SetActivateState(false);
    }

    /*-----------------------------------*/

    protected void SetActivateState(bool isActive)
    {
        this.isActive = isActive;
        OnPowerEvent?.Invoke();
        objAnimator.SetBool("isActive", isActive);
    }

    /*-----------------------------------*/

    protected void PlayStateChangeSound() {}

    /*-----------------------------------*/

    protected void InvokePowerEvent()
    {
        OnPowerEvent?.Invoke();
    }

    #endregion
}
