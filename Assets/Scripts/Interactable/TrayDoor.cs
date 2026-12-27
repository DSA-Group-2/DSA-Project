using UnityEngine;

public class TrayDoor : Interactable
{
    private bool isOpen; 
    private Quaternion closedRot;
    private Quaternion openRot;
    public float openAngle = 90f;
    public float speed = 180f;   // grados por segundo

    // la visagra esta arriba, mal
    private Vector3 bottom = new Vector3(0, -0.24f, 0);  // la distasncia de arriba a abajo del tray
    private Vector3 hinge;      // guarda la nueva posición de bisagra (abajo)

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        closedRot = transform.localRotation;        // la bandeja empieza cerrada, guerda su estado
        openRot = closedRot * Quaternion.Euler(openAngle, 0, 0);    // cerrada + angulo de giro
        if (string.IsNullOrEmpty(promptMessage))
            promptMessage = "Abrir bandeja";
        hinge = transform.localPosition + closedRot * bottom;
    }

    // Update is called once per frame
    void Update()
    {
        Quaternion target = isOpen ? openRot : closedRot;       // si quiero que se abra, destino openRot (2)
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation, target, speed * Time.deltaTime);
        transform.localPosition = hinge - transform.localRotation * bottom;
    }

    protected override void Interact()
    {
        isOpen = !isOpen;   // cambio de intención (1)
    }
}
