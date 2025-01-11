using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UHFPS.Runtime;
using UnityEngine;

public class BoatFloater : MonoBehaviour
{
    public Transform[] floatingPoints;

    [SerializeField] float underWaterDrag = 1f;
    [SerializeField] float underWaterAngularDrag = 1f;

    [SerializeField] float airDrag = 0f;
    [SerializeField] float airAngularDrag = 0.05f;

    [SerializeField] float floatingPower = 15f;

    public float waterHeight = 33f;
    public float waterInitHeight = 33;
    public float underWaterHeight = 32.90f;

    private Rigidbody rb;

    bool isUnderwater;

    int floatersUnderwater;

    public float duration = 5f;
    private float timeElapsed = 0f;
    private bool isForward = true;

    LakePuzzle lakePuzzle;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        lakePuzzle = FindFirstObjectByType<LakePuzzle>();
        waterInitHeight = 33;
        underWaterHeight = 32.90f;
        waterHeight = waterInitHeight;
    }

     private void Update()
    {
        timeElapsed += Time.deltaTime;

        float t = timeElapsed / duration;

        waterHeight = Mathf.Lerp(waterInitHeight, underWaterHeight, t);


        if (timeElapsed > duration)
        {
            isForward = !isForward;
            timeElapsed = 0f;

            if (!isForward)
            {
                float temp = waterInitHeight;
                waterInitHeight = underWaterHeight;
                underWaterHeight = temp;
            }
        }
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < floatingPoints.Length; i++)
        {
            float difference = floatingPoints[i].position.y - waterHeight;

            if(difference < 0)
            {
                rb.AddForceAtPosition(Vector3.up * floatingPower * Mathf.Abs(difference), floatingPoints[i].position, ForceMode.Force);
                floatersUnderwater++;

                if (!isUnderwater)
                {
                    isUnderwater = true;
                    SwitchState(true);
                }

                if (lakePuzzle.spotlightFollow.enabled == false)
                {
                    rb.AddForce(0.01f,0f,0f,ForceMode.Acceleration);
                }
            }
        }

        if(isUnderwater && floatersUnderwater == 0)
        {
            isUnderwater = false;
            SwitchState(false);
        }
    }

    private void SwitchState(bool underwater)
    {
        if (underwater)
        {
            rb.drag = underWaterDrag;
            rb.angularDrag = underWaterAngularDrag;
        }
        else
        {
            rb.drag = airDrag;
            rb.angularDrag = airAngularDrag;
        }
    }
}
