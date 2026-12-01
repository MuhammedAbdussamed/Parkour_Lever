using UnityEngine;

public class Lever : BaseActivationSource
{
    private Animator leverAnim;

    private void Awake()
    {
        leverAnim = GetComponent<Animator>();
    }

    #region ----- Functions -----

    public override void InteractFunction()
    {
        if (isActive)
        {
            TurnOff();
        }
        else
        {
            TurnOn();
        }
    }

    /*------------------------------------------*/

    public override void TurnOn()
    {
        base.TurnOn();
        SetHandleAnimation(true);
    }

    /*---*/

    public override void TurnOff()
    {
        if (isActive)
        {
            isActive = false;
            InvokePowerEvent();
            SetHandleAnimation(false);
        }
    }

    /*------------------------------------------*/

    private void SetHandleAnimation(bool isOpened)
    {
        leverAnim.SetBool("isActive", isOpened);
    }

    #endregion

}
