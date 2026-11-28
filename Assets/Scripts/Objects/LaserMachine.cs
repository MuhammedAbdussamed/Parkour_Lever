using UnityEngine;

public class LaserMachine : MonoBehaviour, BaseInteractable
{
    [Header("Laser Machine Parts")]
    [SerializeField] private GameObject laserHead;
    [SerializeField] private GameObject laserBody;

    // Movement Variables
    private bool isInteracting;
    private Vector3 defaultPos;
    private float[] xBorders = new float[2];        // Lazerin eğilebileceği maksimum sınırlar
    private int index;

    void Awake()
    {
        defaultPos = transform.position;
        xBorders[0] = 0;
        xBorders[1] = -180;
    }

    void Update()
    {
        
    }

    private void InteractFunction()
    {
        // Oyuncunun etkileşimi durumunda bütün eylemler buraya
        TurnHead();
    }

    private void TurnHead()
    {
        Vector3 currentRotation = transform.rotation.eulerAngles;

        
    }
}
