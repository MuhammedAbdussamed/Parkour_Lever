using System.Collections;
using UnityEngine;

public class Teleporter : BaseInteractable
{
    [Header("Lights")]
    [SerializeField] private GameObject[] lights;

    [Header("Lights Material")]
    [SerializeField] private Material turnOnLightMaterial;

    // PLayer Transform Point
    private Transform playerTransformPoint;

    // Player Ref
    private Transform playerTransform;

    void Awake()
    {
        playerTransform = GameObject.FindWithTag("Player").transform;
        playerTransformPoint = transform.Find("PlayerPosition");
    }

    #region ----- Functions -----

    public override void InteractFunction()
    {
        StartCoroutine(EnableEmission());
        StartCoroutine(SetCharacterPos());
    }

    /*---------------------------------------*/

    private IEnumerator SetCharacterPos()
    {
        yield return new WaitForSeconds(3);

        playerTransform.position = playerTransformPoint.position;
        playerTransform.rotation = playerTransformPoint.rotation;
    }

    /*---------------------------------------*/
    
    private IEnumerator EnableEmission()
    {

        SetCharacterPos();

        float duration = 2f;
        float elapsedTime = 0f;

        Material[] materials = new Material[lights.Length];

        for (int i = 0; i < lights.Length; i++)
        {
            materials[i] = lights[i].GetComponent<Renderer>().material;
            materials[i].EnableKeyword("_EMISSION");
        }

        while (elapsedTime < duration)
        {
            float intensity = Mathf.Lerp(0f, 4f, elapsedTime / duration);

            foreach (Material material in materials)
            {
                material.SetColor("_EmissionColor", Color.cyan * intensity);
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        foreach (Material material in materials)
        {
            material.SetColor("_EmissionColor", Color.cyan * 4f);
        }
    }
    #endregion
}
