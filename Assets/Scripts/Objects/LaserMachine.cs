using UnityEngine;

public class LaserMachine : MonoBehaviour
{
    // Childs
    private Transform laserExitPoint;

    public bool isActive;
    public bool isSelected;
    
    void OnEnable()
    {
        
    }

    void OnDisable()
    {

    }

    void Awake()
    {
        laserExitPoint = transform.Find("LaserExitPoint");
    }

    void Update()
    {
        if (isActive)
        {
            SendLaser();
        }
    }

    private void SendLaser()
    {
        Physics.Raycast(laserExitPoint.position, transform.forward, 100f);
    }

    private void SetLaser(bool isOpen)
    {
        isActive = isOpen;
    }
}
