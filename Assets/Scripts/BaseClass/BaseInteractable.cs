using System;
using UnityEngine;

public class BaseInteractable : MonoBehaviour
{
    protected Animator keypadAnim;
    protected AudioSource keypadAudio;

    protected virtual void Awake()
    {
        keypadAnim = GetComponent<Animator>();
        keypadAudio = GetComponent<AudioSource>();
    }

    public virtual void InteractFunction() { }
}
