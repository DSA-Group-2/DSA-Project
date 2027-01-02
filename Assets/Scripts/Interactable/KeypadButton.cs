using UnityEngine;

public class KeyButton : Interactable
{
    public int digito; 
    private KeypadBasement keypad;


    void Start()
    {
        promptMessage = "Pulsar";
        keypad = transform.parent.GetComponentInChildren<KeypadBasement>();

    }

    protected override void Interact()
    {
        keypad.Pulsar(digito);
    }
}