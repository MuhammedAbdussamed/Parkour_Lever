using UnityEngine;

public class TurnObject : MonoBehaviour
{
    [SerializeField] private bool isObjTurnable;
    [SerializeField] private bool isTurningForever;
    [SerializeField] private TurnAxis turnAxis;
    [SerializeField] private float objectTurnSpeed;

    void Update()
    {
        if (isTurningForever)
        {
            TurnTheObject();
        }
    }

    public void TurnTheObject()
    {
        if (isObjTurnable)
        {
            if (turnAxis == TurnAxis.Y)
            {
                transform.Rotate(
                    Vector3.up,
                    objectTurnSpeed * Time.fixedDeltaTime,
                    Space.World
                );
            }
            else if (turnAxis == TurnAxis.X)
            {
                transform.Rotate(
                    Vector3.right,
                    objectTurnSpeed * Time.fixedDeltaTime,
                    Space.World
                );
            }
            else if (turnAxis == TurnAxis.Z)
            {
                transform.Rotate(
                    Vector3.forward,
                    objectTurnSpeed * Time.fixedDeltaTime,
                    Space.World
                );
            }
        }
    }

    enum TurnAxis
    {
        Y,
        X,
        Z
    }
}
