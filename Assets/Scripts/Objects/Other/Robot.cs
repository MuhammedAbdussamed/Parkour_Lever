using System;
using UnityEngine;

public class Robot : BaseInteractable
{

    // Variables
    private RobotState robotState;
    private bool isInteracting;
    private bool isTalkedOnce;

    // Events
    public static event Action<bool,bool> OnRobotInteracted;

    void Awake()
    {
        robotState = RobotState.Idle;
        isTalkedOnce = false;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public override void InteractFunction()
    {
        isInteracting = !isInteracting;
        OnRobotInteracted?.Invoke(isInteracting, isTalkedOnce);
    }

    public enum RobotState
    {
        Idle,
        DialogueWaiting,
        Talking
    }

}
