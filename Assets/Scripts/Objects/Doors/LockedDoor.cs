using TMPro;
using UnityEngine;

public class LockedDoor : BaseInteractable
{
    [Header("Locked Door Text")]
    [SerializeField] private TextMeshProUGUI lockedDoorText;

    // Variables
    private bool isUIActive;

    public override void InteractFunction()
    {
        isUIActive = !isUIActive;
        lockedDoorText.gameObject.SetActive(isUIActive);
    }
}
