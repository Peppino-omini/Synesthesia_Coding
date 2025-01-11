using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LilyTimer : MonoBehaviour
{
    float timer = 0.0f;
    [SerializeField] float LilyResetTimer = 10f;
    Vector3 lilyInitPosition;
    bool isLilyHit = false;
    Animator animator;

    LakePuzzle lakePuzzle;

    // Start is called before the first frame update
    void Start()
    {
        timer = 0.0f;
        isLilyHit = false;
        lilyInitPosition = this.transform.position;
        animator = GetComponent<Animator>();
        lakePuzzle = FindFirstObjectByType<LakePuzzle>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isLilyHit)
        {
            timer += Time.fixedDeltaTime;
        }

        if(timer >= LilyResetTimer && !lakePuzzle.isGameOver)
        {
            this.gameObject.GetComponent<Rigidbody>().useGravity = false;
            StartCoroutine(LilyToInit());
            
        }

        if (transform.position == lilyInitPosition && !animator.enabled)
            animator.enabled = true;
        else if(transform.position != lilyInitPosition)
            animator.enabled = false;
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Boat"))
        {
            BoatCollision boatColl = collision.collider.GetComponent<BoatCollision>();
            if (!boatColl.lakePuzzle.isGameOver)
            {
                isLilyHit = true;
            }
            else
            {
                timer = 0.0f;
            }

        }
        else
        {
            timer = 0.0f;
        }
    }

    private IEnumerator LilyToInit()
    {
        while (isLilyHit)
        {
            this.transform.position = Vector3.MoveTowards(this.transform.position, lilyInitPosition,0.01f * Time.fixedDeltaTime);

            if (this.transform.position == lilyInitPosition)
            {
                animator.enabled = true;
                isLilyHit = false;
                timer = 0.0f;
            }

            yield return null;
        }

    }
}
