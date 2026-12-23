using UnityEngine;

public class SkyboxRotator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 5f;

    private Material skyboxMaterial;

    private void Start()
    {
        skyboxMaterial = RenderSettings.skybox;
    }

    private void Update()
    {
        float rotation = skyboxMaterial.GetFloat("_Rotation");

        rotation += rotationSpeed * Time.deltaTime;

        skyboxMaterial.SetFloat("_Rotation", rotation);
    }
}