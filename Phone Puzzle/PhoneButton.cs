using System.Collections;
using System.Collections.Generic;
using ThunderWire.Attributes;
using UHFPS.Runtime;
using UnityEngine;


[InspectorHeader("PHONE BUTTON")]
public class PhoneButton : MonoBehaviour, IInteractStart
{
    public PhonePuzzle.Button Button = PhonePuzzle.Button.Number0;

    private PhonePuzzle phonePuzzle;

    private void Start()
    {
        phonePuzzle = transform.GetComponentInParent<PhonePuzzle>();
    }

    public void InteractStart()
    {
        phonePuzzle.OnPressButton(Button);
    }
}
