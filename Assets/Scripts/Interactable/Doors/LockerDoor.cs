using UnityEngine;

public class LockerDoor : Interactable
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
        if (!itemSpawned) SpawnItem();

    }

    void SpawnItem()
    {
        itemSpawned = true;                      // ya no vuelve a salir nada
        if (Random.value < 0.7f) return;         // 50 %: vacía

        GameObject prefab = Resources.Load<GameObject>("Loot/" + PickLoot());  // carga el objeto
        GameObject item = Instantiate(prefab, transform.parent);        // pone el object en la escena
        item.transform.localPosition = transform.localPosition + itemOffset;            // pone el objecto donde la taquilla
    }
    string PickLoot()
    {
        float roll = Random.Range(0f, 100f);
        for (int i = 0; i < lootNames.Length; i++)
        {
            roll -= lootWeights[i];
            if (roll <= 0f)
                return lootNames[i];
        }
        return lootNames[0];
        /*
            int roll = Random.Range(0, 100);   // del 0 al 99
        if (roll < 28) return "CargadorPistola";   // 28 %
        if (roll < 53) return "BotiquinRojo";      // 22 %
        if (roll < 68) return "Granada";           // 18 %
        if (roll < 83) return "GranadaHumo";       // 15 %
        if (roll < 91) return "MejoraLinterna";    // 8 %
        if (roll < 96) return "GafasNocturnas";    // 5 %
        if (roll < 99) return "Espada";            // 3 %
        return "PistolaLaser";                     // 1 %
         */
    }
}
