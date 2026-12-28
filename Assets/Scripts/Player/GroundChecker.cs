using System;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private LayerMask raycastIgnLayers;
    [SerializeField] private float raycastDistance = 1f;

    public bool OnGround { get; private set; }

    public FloorType CurrentFloorType { get; private set; } = FloorType.Unknown;

    public event Action<FloorType> OnFloorTypeChanged;

    private void FixedUpdate()
    {
        GroundCheck();
    }

    private void GroundCheck()
    {
        RaycastHit hit;

        if (Physics.Raycast(
            transform.position,
            -transform.up,
            out hit,
            raycastDistance,
            ~raycastIgnLayers))
        {
            OnGround = true;

            Debug.DrawLine(
                transform.position,
                transform.position - transform.up * raycastDistance,
                Color.green);

            CheckFloorTag(hit.collider);
        }
        else
        {
            OnGround = false;

            Debug.DrawLine(
                transform.position,
                transform.position - transform.up * raycastDistance,
                Color.red);

            SetFloorType(FloorType.Default);
        }
    }

    private void CheckFloorTag(Collider col)
    {
        if (col.CompareTag("MetalFloor"))
        {
            SetFloorType(FloorType.Metal);
        }
        else
        {
            SetFloorType(FloorType.Default);
        }
    }

    private void SetFloorType(FloorType newFloorType)
    {
        if (CurrentFloorType == newFloorType)
            return;

        CurrentFloorType = newFloorType;
        OnFloorTypeChanged?.Invoke(CurrentFloorType);
    }

    public enum FloorType
    {
        Unknown,
        Default,
        Metal
    }
}