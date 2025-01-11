using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Newtonsoft.Json.Linq;
using UHFPS.Tools;
using TMPro;
using UHFPS.Runtime;
using ThunderWire.Attributes;


[InspectorHeader("PHONE PUZZLE")]
public class PhonePuzzle : PuzzleBase,ISaveable
{
    public enum Button { Number0, Number1, Number2, Number3, Number4, Number5, Number6, Number7, Number8, Number9, Remove, Confirm }

    public string correctNumber = "0000";
    public uint numberLength = 4;
    public bool UseInteract = false;
    public float callWaitTime = 1f;
    public float hangUpWaitTime = 1f;
    public float SleepWaitTime = 10f;

    public TextMeshPro numberTextMesh;
    public string correctNumberText = "CALLING...";
    public string wrongNumberText = "WRONG NUMBER!";

    public float TextFontSize = 20;
    public float CodeFontSize = 25;

    public Color DefaultColor = Color.white;
    public Color callColor = Color.green;
    public Color wrongNumberColor = Color.red;

    public SoundClip touchToneSound;
    public SoundClip callGrantedSound;
    public SoundClip hangUpSound;

    public UnityEvent OnCallGranted;
    public UnityEvent OnWrongNumber;
    public UnityEvent<int> OnNumberPressed;

    /// <summary>
    /// Granted status of the code lock.
    /// </summary>
    public bool IsNumberCorrect => isNumberCorrect;

    private AudioSource audioSource;
    private string displayText = "";
    private bool isNumberCorrect;
    private bool notUsable;

    private bool confirmPressed;
    private float sleepTime;

    public override void Awake()
    {
        base.Awake();
        audioSource = GetComponent<AudioSource>();
        numberTextMesh.color = DefaultColor;
        numberTextMesh.fontSize = CodeFontSize;
        numberTextMesh.text = "";

        if (UseInteract)
        {
            foreach (var collider in CollidersEnable)
            {
                collider.enabled = true;
            }
        }
    }

    public void OnPressButton(Button button)
    {
        if (isNumberCorrect || notUsable)
            return;

        audioSource.PlayOneShotSoundClip(touchToneSound);
        confirmPressed = false;

        if (button == Button.Confirm)
        {
            if (displayText == correctNumber)
            {
                SetAccessGranted();
                isNumberCorrect = true;
            }
            else
            {
                SetAccessDenied();
                displayText = "";
            }

            confirmPressed = true;
        }
        else if (button == Button.Remove)
        {
            if (displayText.Length > 0)
            {
                displayText = displayText.Remove(displayText.Length - 1);
                numberTextMesh.text = displayText;
            }
        }
        else if (displayText.Length < numberLength)
        {
            displayText += (int)button;
            numberTextMesh.text = displayText;
            OnNumberPressed?.Invoke((int)button);
        }

        if (UseInteract)
        {
            sleepTime = SleepWaitTime;
        }
    }

    public override void InteractStart()
    {
        if (!UseInteract && !isNumberCorrect)
            base.InteractStart();
    }

    public override void Update()
    {
        if (!UseInteract) base.Update();
        else if (!isActive && confirmPressed)
        {
            if (sleepTime > 0) sleepTime -= Time.deltaTime;
            else
            {
                displayText = "";
                numberTextMesh.text = "";
                confirmPressed = false;
            }
        }
    }

    public override void OnBackgroundFade()
    {
        base.OnBackgroundFade();
    }

    public void SetAccessGranted()
    {
        audioSource.PlayOneShotSoundClip(callGrantedSound);
        OnCallGranted?.Invoke();

        numberTextMesh.text = correctNumberText;
        numberTextMesh.color = callColor;
        numberTextMesh.fontSize = TextFontSize;

        notUsable = true;
        canManuallySwitch = false;
        gameManager.ShowControlsInfo(false);
        StartCoroutine(OnAccessUpdated(true,callWaitTime));
    }

    public void SetAccessDenied()
    {
        audioSource.PlayOneShotSoundClip(hangUpSound);
        OnWrongNumber?.Invoke();

        numberTextMesh.text = wrongNumberText;
        numberTextMesh.color = wrongNumberColor;
        numberTextMesh.fontSize = TextFontSize;

        notUsable = true;
        StartCoroutine(OnAccessUpdated(false,hangUpWaitTime));
    }

    IEnumerator OnAccessUpdated(bool granted,float waitTime)
    {
        yield return new WaitForSeconds(waitTime);


        displayText = "";
        numberTextMesh.text = "";
        numberTextMesh.color = DefaultColor;
        numberTextMesh.fontSize = CodeFontSize;

        if (granted)
        {
            if (!UseInteract) SwitchBack();
            else
            {
                confirmPressed = false;
                sleepTime = 0f;
            }

            DisableInteract();
        }

        notUsable = false;
    }

    public StorableCollection OnSave()
    {
        return new StorableCollection()
            {
                { nameof(isNumberCorrect), isNumberCorrect }
            };
    }

    public void OnLoad(JToken data)
    {
        isNumberCorrect = (bool)data[nameof(isNumberCorrect)];
        if (isNumberCorrect) DisableInteract();

        numberTextMesh.text = "";
        displayText = "";
    }
}
