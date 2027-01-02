using UnityEngine;

public class PuertaAula : Interactable
{
    public float openAngle = -85f;
    public float speed = 180f;
    public bool startsOpen = false;    //Saber si empiza abierta

    private bool isOpen;
    private Quaternion closedRot;
    private Quaternion openRot;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);

        promptMessage = startsOpen ? "Cerrar puerta" : "Abrir puerta";
    }

    void Update()
    {
        Quaternion target = isOpen ? openRot : closedRot;

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            target,
            speed * Time.deltaTime);
    }

    protected override void Interact()
    {
        isOpen = !isOpen;

        promptMessage = (isOpen != startsOpen) ? "Cerrar puerta" : "Abrir puerta";
    }
}