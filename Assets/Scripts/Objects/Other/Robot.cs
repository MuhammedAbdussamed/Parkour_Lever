using System;
using UnityEngine;

public class Robot : BaseInteractable
{
    // Components 
    private Animator robotAnimator;

    // Variables
    private RobotState robotState;
    private bool isInteracting;
    private bool isTalkedOnce;

    // Events
    public static event Action<bool,bool> OnRobotInteracted;

    void Awake()
    {
        robotAnimator = GetComponent<Animator>();
        SwitchAnimState(RobotState.Idle);
        isTalkedOnce = false;
    }

    public override void InteractFunction()
    {
        isInteracting = !isInteracting;
        OnRobotInteracted?.Invoke(isInteracting, isTalkedOnce);
    }

    public void SwitchAnimState(RobotState robotState)
    {
        this.robotState = robotState;

        switch (robotState)
        {
            case RobotState.Idle:
                SetAnimationState(RobotState.Idle);
                break;

            case RobotState.DialogueWaiting:
                SetAnimationState(RobotState.DialogueWaiting);
                break;

            case RobotState.Talking:
                SetAnimationState(RobotState.Talking);
                break;

        }
    }

    private void SetAnimationState(RobotState robotState)
    {
        float animIndex = (float)robotState;

        robotAnimator.SetFloat("AnimationState", animIndex);
    }

    public enum RobotState
    {
        Idle,
        DialogueWaiting,
        Talking
    }

}
