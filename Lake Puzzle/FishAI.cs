using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FishAI : MonoBehaviour
{
    [SerializeField] Transform[] fishStopPositions;
    NavMeshAgent fish;
    GameObject boat;
    LakePuzzle lakePuzzle;
    BoatCollision boatCollision;
    Vector3 startPosition;
    public bool canMove = false;
    Outline fishOutline;
    float startOutline;
   public bool isInSpawn = false;
    // Start is called before the first frame update
    void Start()
    {
        fish = GetComponent<NavMeshAgent>();
        boat = FindFirstObjectByType<BoatCollision>().gameObject;

        boatCollision = boat.GetComponent<BoatCollision>();
        lakePuzzle = boatCollision.lakePuzzle;
        startPosition = this.transform.position;
        fishOutline = fish.GetComponentInChildren<Outline>();
        startOutline = fishOutline.OutlineWidth;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("canMove:" + canMove);

        if (canMove)
        {
            if (!isInSpawn)
            {
                isInSpawn = false;
                fish.ResetPath();
                StopCoroutine("SetSpawnPath");
            }

            if (fishOutline.OutlineWidth != startOutline)
                 fishOutline.OutlineWidth = startOutline;

            Vector3 boatPosition = new Vector3(boat.transform.position.x, startPosition.y, boat.transform.position.z);

            fish.SetDestination(boatPosition);
            fish.transform.LookAt(boat.transform);

        }
        else
        {
            if(fishOutline.OutlineWidth != 0)
                fishOutline.OutlineWidth = 0;

            

            if (Vector3.Distance(startPosition,fish.transform.position) <= 0.3f && !isInSpawn)
            {
               isInSpawn = true;
                fish.ResetPath();
            }
            else if (isInSpawn)
            {
                StartCoroutine(SetSpawnPath());
            }
            else
            {
                fish.SetDestination(startPosition);
                fish.transform.LookAt(startPosition);              
            }
        }

        if (lakePuzzle.isGameOver)
        {
            this.transform.position = startPosition;
        }

    }


    IEnumerator SetSpawnPath()
    {
        Transform destination = fishStopPositions[Random.Range(0, fishStopPositions.Length)];
        Vector3 fishDestination = destination.position;
        
        while (Vector3.Distance(fishDestination,fish.transform.position) >= 0.3f && canMove == false)
        {
            fish.SetDestination(fishDestination);
            //fish.transform.LookAt(destination);
            yield return null;
        }
        fish.ResetPath();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Boat"))
        {
            boatCollision.HitObstacle(3, collision);
        }
    }
}
