using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UHFPS.Runtime;
using UHFPS.Input;
using ThunderWire.Attributes;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
using TMPro;
using UHFPS.Tools;
using UnityEngine.UI;


[InspectorHeader("LAKE PUZZLE")]
public class LakePuzzle : PuzzleBase
{
    [Header("PUZZLE OBJECTS")]
    [SerializeField] ItemProperty boatGUID;
    [SerializeField] GameObject boat;
    [SerializeField] public Light spotlightFollow;
    [SerializeField] public GameObject greenLensBoat;
    [SerializeField] GameObject fish;
    [SerializeField] Animator boatAnim;
    [SerializeField] LayerMask layerMask;
    [SerializeField] InputActionReference mouse;
    public BoatCollision boatColl;
    public GreenLens greenLens;
    Rigidbody rb;
    HintTrigger hint;

    Vector3 boatStartPosition;
    Quaternion boatStartRotation;
    Vector3 boatAnimStartPos;
    Quaternion boatAnimStartRot;

    Quaternion previousRotation;
    Vector3 previousForward;
    Quaternion spotlightStartRotation;
    Vector2 mouseRotation;

   

    [Space(5)]

    [Header("BOAT ATTRIBUTES")]
    [SerializeField] float mouseSpeed = 2f;
    [SerializeField] public float speedBoat = 0.5f;
    [SerializeField] float rotationSpeed = 25f;
    [SerializeField] float boatYOffset = 0.5f;
    public int lives = 3;
    int resetLives;

    [Space(5)]

    [Header("UI")]
    public GameObject canvasPuzzle;
    public TextMeshProUGUI livesText;
    public GameObject livesPanel;
    public GameObject gameOverPanel;
    public GameObject[] livesImg;

    [Header("TUTORIAL")]
    [SerializeField] GameObject tutorialCanvas;
    [SerializeField] Image tutorialPanel;
    [SerializeField] TextMeshProUGUI tutorialText;
    [SerializeField] Image moveMouseImg;
    [SerializeField] Image confirmImg;
    int tutorialCount = 0;


    [Space(5)]

    [Header("SOUND EFFECTS")]
    public AudioClip boatBounce;
    public AudioClip boatSplash;

    public bool isGameOver = false;
    bool isPlaced = false;
    bool isRotating;
    public bool isTutorial;
    bool isFading = false;
    public bool canFishMove => isActive;

    private void Start()
    {
        PlayerPrefs.DeleteKey("BoatTutorial");
        boatAnim = boat.transform.GetChild(0).GetComponent<Animator>();
        rb = boat.GetComponent<Rigidbody>();
        isTutorial = !PlayerPrefs.HasKey("BoatTutorial");
    }

    private void OnEnable()
    {
        mouse.action.Enable();
    }

    private void OnDisable()
    {
        mouse.action.Disable();
    }

     private new void Update()
     {
        if (PlayerPrefs.HasKey("BoatTutorial"))
        {
            if (InputManager.ReadButtonOnce(GetInstanceID(), Controls.EXAMINE) && isActive && canManuallySwitch)
            {
                SwitchBack();
                Restart();
            }
        }

        if (lives <= 0 && !boat.GetComponent<BoatCollision>().isBouncing)
        {
            if (!isGameOver)
            {
                isGameOver = true;
                boatAnim.SetBool("IsGameOver", true);

                //livesPanel.SetActive(false);
                //gameOverPanel.SetActive(true);
                boat.GetComponent<Rigidbody>().velocity = Vector3.zero;

                StartCoroutine(WaitForDeathAnim());
            }

        }
     }

    private void FixedUpdate()
    {
        BoatController();    
        
    }


    public override void InteractStart()
    {
        if (Inventory.Instance.ContainsItem(boatGUID.GUID) && isPlaced == false)
        {
            base.InteractStart();
            Init();
            if(isTutorial)
                StartCoroutine(DoTutorial());
            Inventory.Instance.RemoveItem(boatGUID.GUID);
            boat.SetActive(true);
            isPlaced = true;
        }
        else
        {
            if (isPlaced)
            {
                base.InteractStart();
                boat.SetActive(true);
                canvasPuzzle.SetActive(true);
                fish.GetComponent<FishAI>().canMove = true;
            }
            else
            {
                hint = GetComponent<HintTrigger>();
                hint.TriggerHint();
            }
        }

    }

    
    public void Init()
    {
        boatStartPosition = boat.transform.position;
        spotlightStartRotation = spotlightFollow.transform.rotation;
        boatStartRotation = boat.transform.rotation;
        boatAnimStartPos = boatAnim.transform.position;
        boatAnimStartRot = boatAnim.transform.rotation;
        resetLives = lives;
        canvasPuzzle.SetActive(true);
    }

    public void Restart()
    {

        if (greenLens.hasGreenLens)
        {
            greenLens.hasGreenLens = false;
            greenLensBoat.SetActive(false);
            greenLens.greenLensPickUp.SetActive(true);
            greenLens.gameObject.GetComponent<Collider>().enabled = true;
        }

        isGameOver = false;
        //gameOverPanel.SetActive(false);
        //livesPanel.SetActive(true);
        boat.transform.position = boatStartPosition;
        boat.transform.rotation = boatStartRotation;
        boatAnim.transform.position = boatAnimStartPos;
        boatAnim.transform.rotation = boatAnimStartRot;
        spotlightFollow.transform.rotation = spotlightStartRotation;

        lives = resetLives;
        for(int i = 0; i < livesImg.Length; i++)
        {
            livesImg[i].SetActive(true);
        }

        Debug.Log(CheckLily());

        if(!CheckLily())
            StartCoroutine(MoveLiliesToInitialPositions());

        boat.GetComponent<Rigidbody>().velocity = Vector3.zero;
        //livesText.text = lives.ToString();
        boat.GetComponent<BoatCollision>().StopBounce();
        boatAnim.SetBool("IsGameOver", false);

        boat.SetActive(false);

        //aggiungere dialogo protagonista per aver perso
    }

    public void BoatController()
    {
        //if (InputManager.ReadButtonOnce(this, Controls.EXAMINE))
        //{
        //    SwitchBack();
        //    canvasPuzzle.SetActive(false);
        //}

        if (!isActive)
        {
            spotlightFollow.enabled = false;
            canvasPuzzle.SetActive(false);
            fish.GetComponent<FishAI>().canMove = false;
        }
        else if(!isGameOver)
        {
            
            Quaternion boatRotation = new Quaternion(0f, boat.transform.rotation.y, 0f, boat.transform.rotation.w);

            float rotationAmount = Quaternion.Angle(boatRotation, previousRotation);
            isRotating = rotationAmount != 0;

            previousRotation = boatRotation;



            Vector3 rotDir = Vector3.Cross(previousForward, boat.transform.forward);

            previousForward = boat.transform.forward;


            Vector3 torque = new Vector3(0, 1, 0);

            Debug.Log(rotDir.y);
            if (rotationAmount >= 1.50f && isRotating)
            {
                if (rotDir.y > 0)
                    rb.AddTorque(torque);
                else if(rotDir.y < 0)
                    rb.AddTorque(-torque);

            }
            else
            {
                rb.angularVelocity = Vector3.zero;
            }



            //Debug.Log(rotationAmount);

            Vector3 angularVelocity = rb.angularVelocity;

            float turnSpeed = Mathf.Abs(angularVelocity.y);


            if (turnSpeed > 1.50f)
            {
                isGameOver = true;
                boatAnim.SetBool("IsGameOver", true);
                StartCoroutine(WaitForDeathAnim());
            }


            //if (rotationAmount >= 1.50f && isRotating)
            //{
            //    if (boatRotation.y <= 0f || boatRotation.y >= 90f)
            //    {
            //        isGameOver = true;
            //        boatAnim.SetBool("IsGameOver", true);
            //        StartCoroutine(WaitForDeathAnim());
            //        totalRotation = 0f;
            //    }

            //}

            //if (rotationAmount <= 0f)
            //{
            //    totalRotation = 0f;
            //}

            //Debug.Log(rotationAmount);

            spotlightFollow.enabled = true;
            mouseRotation = mouse.action.ReadValue<Vector2>();


            spotlightFollow.transform.Rotate(-PuzzleCamera.transform.right, mouseRotation.y * mouseSpeed * Time.deltaTime, Space.World);
            spotlightFollow.transform.Rotate(PuzzleCamera.transform.up, mouseRotation.x * mouseSpeed * Time.deltaTime, Space.World);


            if(!boatColl.isBouncing && !isTutorial)
                boat.transform.Translate(Vector3.forward * speedBoat * Time.deltaTime);

           
            RaycastHit hit;

            if (Physics.Raycast(spotlightFollow.transform.position, spotlightFollow.transform.forward, out hit, spotlightFollow.range))
            {
                if(hit.collider.tag == "Water" || hit.collider.tag == "Obstacle" || hit.collider.tag == "Rock" || hit.collider.tag == "Waterlily" || hit.collider.tag == "GreenLens" || hit.collider.tag == "Branches" || hit.collider.tag == "Log")
                {
                    Debug.DrawRay(spotlightFollow.transform.position, spotlightFollow.transform.forward * 40f, Color.red, 0.2f);
                    if (!boatColl.isBouncing && !isTutorial)
                    {
                        //Debug.LogFormat("Hit Point {0}x, {1}y, {2}z", hit.point.x, hit.point.y, hit.point.z);
                       //Debug.LogFormat("Hit Normal{0}x, {1}y, {2}z", hit.normal.x, hit.normal.y, hit.normal.z);

                        Vector3 target = new Vector3(hit.point.x - boat.transform.position.x, 0, hit.point.z - boat.transform.position.z);
                        //target.y = 0;

                        Quaternion targetRotation = Quaternion.LookRotation(target, Vector3.up);

                       
                        boat.transform.rotation = Quaternion.RotateTowards(boatRotation, targetRotation, rotationSpeed * Time.deltaTime);

                    }
                }
                else if(hit.collider.tag == "Ground")
                {
                    spotlightFollow.transform.LookAt(boat.transform.position + boat.transform.forward * 2);
                }

                //Debug.Log(boat.transform.rotation.y);
            }
        }
    }

    public new void SwitchBack()
    {
        if(!isTutorial)
            base.SwitchBack();
    }
    public void DisableInteract()
    {
        base.DisableInteract();
    }

    public IEnumerator MoveLiliesToInitialPositions()
    {
        bool allAtInitialPosition = false;
        while (!allAtInitialPosition)
        {
            allAtInitialPosition = true;
            for (int i = 0; i < boatColl.waterLily.Length; i++)
            {
                boatColl.waterLily[i].GetComponent<Rigidbody>().useGravity = false;
                boatColl.waterLily[i].transform.position = Vector3.MoveTowards(boatColl.waterLily[i].transform.position, boatColl.lilyInitPos[i], Time.deltaTime * 3f);
                if (boatColl.waterLily[i].transform.position != boatColl.lilyInitPos[i])
                {
                    allAtInitialPosition = false;
                }
            }
            yield return null;
        }
        
    }

    bool CheckLily()
    {
        int count = 0;

        for (int i = 0; i < boatColl.waterLily.Length; i++)
        {
            if (boatColl.waterLily[i].transform.position == boatColl.lilyInitPos[i])
            {
                count++;
            }
        }

        if (count == boatColl.waterLily.Length)
            return true;
        else
            return false;
    }

    IEnumerator WaitForDeathAnim()
    {
        yield return new WaitUntil(() => boatAnim.GetCurrentAnimatorStateInfo(0).IsName("Death") && boatAnim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.7f);
        boatColl.audioSource.PlayOneShot(boatSplash);
        yield return new WaitForSeconds(2f);
        yield return new WaitForAnimatorStateEnd(boatAnim,"Death");
        Restart();
        SwitchBack();
    }


    IEnumerator EnableTutorial(float startAlpha,float endAlpha,float duration)
    {
        if (isTutorial)
        {
            float elapsedTime = 0f;

            isFading = true;
            while(elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                tutorialPanel.fillAmount = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
                tutorialText.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);

                if (tutorialCount >= 0 && tutorialCount < 2)
                    moveMouseImg.fillAmount = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
                else
                    moveMouseImg.gameObject.SetActive(false);

                yield return null;               
            }

            if(tutorialPanel.fillAmount >= 1)
                yield return new WaitForSeconds(2f);

            elapsedTime = 0;

            while(elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                confirmImg.fillAmount = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
                yield return null;
            }

        }

        isFading = false;
        tutorialCount++;
    }

    void FadeTutorial()
    {
       StartCoroutine(EnableTutorial(1f, 0, 1f));
    }


    IEnumerator DoTutorial()
    {

        StartCoroutine(EnableTutorial(0f, 1f, 1f));

        yield return new WaitUntil(() => InputManager.ReadButtonOnce(this, Controls.LEFT_BUTTON) && !isFading);

        FadeTutorial();

        yield return new WaitUntil(() => InputManager.ReadInput(Controls.LOOK, out Vector2 direction) && !isFading);
            
        isTutorial = false;
        yield return new WaitForSeconds(2f);
        isTutorial = true;
        tutorialText.text = "The boat will follow your light and rotate accordingly \nWatch out for obstacles and don't let your boat roll over!";
        StartCoroutine(EnableTutorial(0f, 1f, 1f));
        
        yield return new WaitUntil(() => InputManager.ReadButtonOnce(this, Controls.LEFT_BUTTON) && !isFading);

        tutorialText.text = "Dirty water will slow you down";
        PuzzleCamera.LookAt = GameObject.FindWithTag("DirtyWat").transform;

        yield return new WaitUntil(() => InputManager.ReadButtonOnce(this, Controls.LEFT_BUTTON));

        PuzzleCamera.LookAt = fish.transform;
        tutorialText.text = "Oh, the fish is coming! don't forget to dodge it!";
        fish.SetActive(true);
        fish.GetComponent<FishAI>().canMove = true;

        yield return new WaitUntil(() => InputManager.ReadButtonOnce(this, Controls.LEFT_BUTTON));

        PuzzleCamera.LookAt = boat.transform;
        FadeTutorial();
        PlayerPrefs.SetInt("BoatTutorial", 0);
        isTutorial = false;
        yield return new WaitUntil(() => !isFading);

        fish.GetComponent<FishAI>().canMove = true;
        tutorialCanvas.SetActive(false);
    }
}
