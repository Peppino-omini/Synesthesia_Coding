using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BoatCollision : MonoBehaviour
{

    [SerializeField] public float bounce;
    float slowDownSpeed;
    float boatStartSpeed;
    Rigidbody rb;
    public LakePuzzle lakePuzzle;
    

    public GameObject[] waterLily;
    public Vector3[] lilyInitPos;


    public bool isBouncing = false;

    [Header("DAMAGE VALUES")]
    public int branchesDamage = 1;
    public int rockDamage = 2;
    public int logDamage = 3;
    public int waterlilyDamage = 1;

    [HideInInspector] public AudioSource audioSource;
    private void Start()
    {
        lakePuzzle = FindAnyObjectByType<LakePuzzle>();
        rb = GetComponent<Rigidbody>();

        waterLily = GameObject.FindGameObjectsWithTag("Waterlily");
        lilyInitPos = new Vector3[waterLily.Length];
         
        for (int i = 0; i < waterLily.Length; i++)
        {
            lilyInitPos[i] = waterLily[i].transform.position;

        }

        audioSource = GetComponent<AudioSource>();

        boatStartSpeed = lakePuzzle.speedBoat;
        slowDownSpeed = boatStartSpeed / 2;
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Branches"))
        {

            HitObstacle(branchesDamage, collision);
 
        }

        if (collision.collider.CompareTag("Waterlily"))
        {

            collision.collider.GetComponent<Animator>().enabled = false;

            //Debug.Log("Colpito");

            //rb.AddForce(collision.contacts[0].normal * bounce);
            //isBouncing = true;
            //Invoke("StopBounce", 0.7f);
            //lakePuzzle.lives -= 1;
            //lakePuzzle.livesImg[lakePuzzle.lives].SetActive(false);
            //// testPuzzle.livesText.text = testPuzzle.lives.ToString();

            HitObstacle(waterlilyDamage, collision);
            collision.collider.GetComponent<Rigidbody>().useGravity = true;
            
        }

        if (collision.collider.CompareTag("Rock"))
        {
            HitObstacle(rockDamage, collision);
        }

        if (collision.collider.CompareTag("Log"))
        {
            HitObstacle(logDamage, collision);
        }
       
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("End") && lakePuzzle.greenLens.hasGreenLens)
        {
            lakePuzzle.SwitchBack();
            lakePuzzle.DisableInteract();
            lakePuzzle.canvasPuzzle.SetActive(false);
            this.gameObject.GetComponent<Collider>().enabled = false;
        }

        if (other.gameObject.CompareTag("DirtyWat"))
        {
            lakePuzzle.speedBoat = slowDownSpeed;
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("DirtyWat"))
        {
            lakePuzzle.speedBoat = boatStartSpeed;
        }
    }

    public void StopBounce()
    {
        isBouncing = false;
        rb.velocity = Vector3.zero;
    }

    public void HitObstacle(int livesToLose,Collision collision)
    {
        Debug.Log("Colpito");
        audioSource.PlayOneShot(lakePuzzle.boatBounce);
       
        rb.AddForce(collision.contacts[0].normal * bounce);
        isBouncing = true;
        Invoke("StopBounce", 0.7f);

       
        for (int i = 0; i < livesToLose; i++)
        {
            int lifeIndex = lakePuzzle.lives - 1 - i; 
            if (lifeIndex >= 0 && lifeIndex < lakePuzzle.livesImg.Length && lakePuzzle.livesImg[lifeIndex] != null)
            {
                lakePuzzle.livesImg[lifeIndex].SetActive(false);
            }
        }

       
        lakePuzzle.lives -= livesToLose;

        
        if (lakePuzzle.lives < 0)
        {
            lakePuzzle.lives = 0;
        }
        // testPuzzle.livesText.text = testPuzzle.lives.ToString();
    }
}
