using UnityEngine;

public class RoomDoor : Interactable
{
    public float openAngle = -90f;
    public float speed = 180f;   // grados por segundo

    private string[] lootNames = {
    "CargadorPistola", "BotiquinRojo", "Granada", "GranadaHumo",
    "MejoraLinterna", "GafasNocturnas", "Espada", "PistolaLaser"
    };
    private float[] lootWeights = { 28f, 25f, 15f, 15f, 8f, 5f, 3f, 1f };
    private Vector3 itemOffset = new Vector3(0.15f, 0f, -0.25f);
    private bool itemSpawned = false;

    private bool isOpen;
    private Quaternion closedRot;
    private Quaternion openRot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        closedRot = transform.localRotation;        // la puerta empieza cerrada, guerda su estado
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);    // cerrada + angulo de giro
        if (string.IsNullOrEmpty(promptMessage))
            promptMessage = "Abrir taquilla";
        if (transform.parent.name.Contains("Volcada"))
            itemOffset = new Vector3(-0.27f, 0f, -0.25f);       // cambiamos el offset a la taquilla volcada pk no se coloca bien
    }

    // Update is called once per frameo
    void Update()
    {
        Quaternion target = isOpen ? openRot : closedRot;       // si quiero que se abra, destino openRot (2)
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation, target, speed * Time.deltaTime);
    }

    protected override void Interact()
    {
        isOpen = !isOpen;   // cambio de intención (1)
    }

}
