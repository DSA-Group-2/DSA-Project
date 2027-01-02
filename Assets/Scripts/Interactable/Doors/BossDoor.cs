using UnityEngine;

public class BossDoor : Interactable
{
    public static bool codeOk;           // lo pone a true el teclado

    public Transform rightDoor;          // hoja derecha
    public Transform leftDoor;           // hoja izquierda
    public GameObject middleLight;       // la línea de luz entre las hojas
    public float openAngle = -90f;
    public float speed = 180f;           // grados por segundo

    private bool isOpen;
    private Quaternion rightClosed, rightOpen;
    private Quaternion leftClosed, leftOpen;

    void Start()
    {
        codeOk = false;

        rightClosed = rightDoor.localRotation;
        rightOpen = rightClosed * Quaternion.Euler(0, openAngle, 0);    // la derecha gira openAngle

        leftClosed = leftDoor.localRotation;
        leftOpen = leftClosed * Quaternion.Euler(0, -openAngle, 0);     // la izquierda, el mismo ángulo con el signo cambiado

        if (string.IsNullOrEmpty(promptMessage))
            promptMessage = "Abrir Puerta";
    }

    void Update()
    {
        Quaternion rightTarget = isOpen ? rightOpen : rightClosed;
        Quaternion leftTarget = isOpen ? leftOpen : leftClosed;

        rightDoor.localRotation = Quaternion.RotateTowards(rightDoor.localRotation, rightTarget, speed * Time.deltaTime);
        leftDoor.localRotation = Quaternion.RotateTowards(leftDoor.localRotation, leftTarget, speed * Time.deltaTime);
        middleLight.SetActive(rightDoor.localRotation == rightClosed);   // solo se ve si la hoja está del todo cerrada
    }

    protected override void Interact()
    {
        if (!codeOk || !Candado.abierto) return;   // si falta el código o el candado, no se abre
            isOpen = !isOpen;
    }
}