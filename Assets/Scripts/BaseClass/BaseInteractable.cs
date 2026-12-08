using System;
using UnityEngine;

public class BaseInteractable : MonoBehaviour
{
    protected Animator objAnimator;
    protected AudioSource objAudio;

    protected virtual void Awake()
    {
        objAnimator = GetComponent<Animator>();
        objAudio = GetComponent<AudioSource>();
    }

    public virtual void InteractFunction() { }
}
