using System.Collections;
using TMPro;
using UnityEngine;

public class LockedDoor : BaseInteractable
{
    [Header("Locked Door Text")]
    [SerializeField] private TextMeshProUGUI lockedObjText;
    [SerializeField] private float textShowingSpeed;

    public override void InteractFunction()
    {
        lockedObjText.gameObject.SetActive(true);
        StartCoroutine(SetLockedTextAlpha());
    }

    private IEnumerator SetLockedTextAlpha()
    {
        lockedObjText.alpha = 0;
        
        while (lockedObjText.alpha < 1)
        {
            lockedObjText.alpha = Mathf.MoveTowards(
                lockedObjText.alpha,
                1,
                textShowingSpeed * Time.deltaTime
                );

            yield return null;
        }

        yield return new WaitForSeconds(2f);

        while (lockedObjText.alpha > 0)
        {
            lockedObjText.alpha = Mathf.MoveTowards(
                lockedObjText.alpha,
                0,
                textShowingSpeed * Time.deltaTime
                );

            yield return null;
        }

        lockedObjText.gameObject.SetActive(false);

    }
}
