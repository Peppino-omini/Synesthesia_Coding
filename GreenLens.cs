using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GreenLens : MonoBehaviour
{
    public bool hasGreenLens = false;
    public BoatCollision boatCollision;
    public GameObject greenLensPickUp;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Boat"))
        {
            GetGreenLens(other);          
        }

        
    }


    public void GetGreenLens(Collider other)
    {
        boatCollision = other.GetComponent<BoatCollision>();
        boatCollision.lakePuzzle.greenLensBoat.SetActive(true);
        this.gameObject.GetComponent<Collider>().enabled = false;
        greenLensPickUp.SetActive(false);
        //boatCollision.lakePuzzle.ResetLily();
        StartCoroutine(MoveLiliesToInitialPositions());
        hasGreenLens = true;
        
    }

    private IEnumerator MoveLiliesToInitialPositions()
    {
        bool allAtInitialPosition = false;
        while (!allAtInitialPosition)
        {
            allAtInitialPosition = true;
            for (int i = 0; i < boatCollision.waterLily.Length; i++)
            {
                boatCollision.waterLily[i].GetComponent<Rigidbody>().useGravity = false;
                boatCollision.waterLily[i].transform.position = Vector3.MoveTowards(boatCollision.waterLily[i].transform.position, boatCollision.lilyInitPos[i], Time.deltaTime * 3f);
                if (boatCollision.waterLily[i].transform.position != boatCollision.lilyInitPos[i])
                {
                    allAtInitialPosition = false;
                }
            }
            yield return null;
        }
       
    }

}
