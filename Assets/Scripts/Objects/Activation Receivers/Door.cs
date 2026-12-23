using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Door : BaseActivationReceivers
{
    [Header("Door Parts")]
    [SerializeField] private Transform[] doorParts;

    [Header("Door Stats")]
    [SerializeField] private float slideDistance;
    [SerializeField] private bool isOtomatic;
    private float openingSpeed;

    // Variables
    private Vector3[] defaultPartPositions;
    private bool isPlayerNearby;

    void Awake()
    {
        openingSpeed = 2.5f;

        defaultPartPositions = new Vector3[doorParts.Length];

        AssignDoorPartsPos();
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            isPlayerNearby = true;
        }
    }

    void OnTriggerExit(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }

    void Update()
    {
        if (!isOtomatic)
        {
            ActivateFunction();
        }

        if (isPlayerNearby && isOtomatic)
        {
            SlideLeftRight(true);
        }
        else if (!isPlayerNearby && isOtomatic)
        {
            SlideLeftRight(false);
        }

    }

    #region ----- Functions -----

    

    /*---------------------------------------------*/

    protected override void ActivateFunction()
    {
        SlideLeftRight(isActive);
    }

    /*---------------------------------------------*/

    void SlideLeftRight(bool isOpened)
    {
        for (int i = 0; i < doorParts.Length; i++)
        {
            Vector3 targetPosition = defaultPartPositions[i];

            if (isOpened)
                targetPosition.x += (i == 0 ? slideDistance : -slideDistance);

            doorParts[i].localPosition = Vector3.MoveTowards(
                doorParts[i].localPosition,
                targetPosition,
                openingSpeed * Time.deltaTime
            );
        }
    }

    /*-------------------------------------------*/

    private void AssignDoorPartsPos()
    {
        for (int i = 0; i < doorParts.Length; i++)
        {
            defaultPartPositions[i] = doorParts[i].localPosition;
        }
    }

    #endregion
}
