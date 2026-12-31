using UnityEngine;
using UnityEngine.Video;

public class PosClamper : MonoBehaviour
{
    [Header("Position Target")]
    [SerializeField] private Transform targetPos;

    void Update()
    {
        ClampPos();
    }

    void ClampPos()
    {
        transform.position = targetPos.position;
    }

    
}
