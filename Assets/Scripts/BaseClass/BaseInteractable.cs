using UnityEngine;

public class BaseInteractable : MonoBehaviour
{
    [SerializeField] public bool isTurnable;
    public virtual void InteractFunction() { }
}
