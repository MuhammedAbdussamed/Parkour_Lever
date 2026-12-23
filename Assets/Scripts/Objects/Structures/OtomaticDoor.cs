using UnityEngine;

public class OtomaticDoor : MonoBehaviour
{
    private Animator doorAnimator;

    void Awake()
    {
        doorAnimator = GetComponent<Animator>();
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            doorAnimator.SetBool("isActive", true);
        }
    }

    void OnTriggerExit(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            doorAnimator.SetBool("isActive", false);
        }
    }
}
