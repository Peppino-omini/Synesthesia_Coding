using UHFPS.Runtime;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UHFPS.Input;
using Unity.IO.LowLevel.Unsafe;
using System.Security.Permissions;




public class ColorChange : MonoBehaviour
{
    
    public  GameObject flashlight;

    int index = 0; // Contatore dei colori
    public Light[] flashlightColor; // Array delle Luci


    public bool[] colori = { true, false, false, false };   // Array Booleano che conferma il tipo di Luce

    [SerializeField]
    AudioClip colorChange;

    AudioSource changeSound;

    [SerializeField] InputActionReference changeF; // Reference Input System presa dall'ActionMap




    /// 
    /// 
    /// </summary>

    public LayerMask flowerLayer;
    public float torchRange = 10f;
    public float dissolveSpeed = 0.1f;
    public float maxDissolveDistance = 3.5f;

    private RaycastHit[] hits;

    //

    // Start is called before the first frame update
    void Start()
    {
        flashlightColor[index].enabled = true;
        changeSound = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        changeF.action.started += ChangeColor; // Alla pressione del tasto cambia colore
    }

    private void OnDisable()
    {
        changeF.action.started -= ChangeColor; // Non chiamare più il metodo una volta iniziata l'azione
    }


    // Update is called once per frame
    void Update()
    {
        if (!flashlight.activeInHierarchy)
        {
            index = 0;
            for (int i = 0; i < flashlightColor.Length; i++)
            {    
               flashlightColor[i].enabled = false;           
            }
        }


        // ritorna al colore bianco una volta disattivata la torcia


        hits = Physics.RaycastAll(transform.position, transform.forward, torchRange);
/*
        // Prima resettiamo tutti i fiori visti l'ultima volta
        foreach (var flower in FindObjectsOfType<Flower_disolve>())
        {
            flower.ResetDissolve();
        }
*/

        // Poi aggiorniamo i fiori attualmente colpiti dalla torcia
        foreach (var hit in hits)
        {
            if (hits[0].collider.tag == "YellowFlower")
            {
                Debug.Log("Fratm");
                float distance = Vector3.Distance(transform.position, hit.point);
                float dissolveThreshold = Mathf.Clamp01(1 - (distance / maxDissolveDistance));
                Flower_disolve flower = hit.collider.GetComponent<Flower_disolve>();
                if (flower != null)
                {
                    Debug.Log("Fratm Gino");
                    flower.Dissolve(dissolveThreshold * dissolveSpeed * Time.deltaTime);
                }
            }
        }
    }



    private void ChangeColor(InputAction.CallbackContext context)
    {

        if (flashlight.activeInHierarchy && !GameManager.Instance.IsPaused && !GameManager.Instance.IsInventoryShown && !GameManager.Instance.ControlsInfoPanel.isActiveAndEnabled) 
        {  // esegui il cambio colore solo se il gioco non è in "pausa"

            int nextIndex = (index + 1) % flashlightColor.Length; // alla pressione di F scorri al colore successivo dell'array
            
            while (colori[nextIndex] == false)// cicla fino a quando non trovi il colore con bool vero e poi cambia colore
            {
                nextIndex = (nextIndex + 1) % flashlightColor.Length; // se il colore non ha bool vera continua a scorrere
                
            }
                                                            
            flashlightColor[index].enabled = false;
            flashlightColor[nextIndex].enabled = true;
            //trovato il colore con bool vera, disattiva il corrente e poi attiva il colore trovato
           
            changeSound.PlayOneShot(colorChange);
            index = nextIndex; // registra l'indice corrente
        }

        
           
        

    }



}