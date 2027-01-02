using System.Collections;
using System.Net;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.UI;   // para Image

public class Inventory : MonoBehaviour
{
    public GameObject panel;
    private InputManager input;
    private bool isOpen;

    public string SelectedItemId { get; private set; }

    private Image[] slotBackgrounds;
    private Color[] originalColors;

    public Color selectedColor = Color.green;

    public float coins;

    [System.NonSerialized] public string uri = "https://dsa2.upc.edu/dsaApp";
    public string username = "ElChavalPeca";
    public Transform grid;      // el objeto Grid padre de los huecos



    [System.Serializable]
    public class Item
    {

        public string name;
        public Sprite icon;
        public string id;
        public int count;    

    }
    public Item[] InventoryItems;
    public TextMeshProUGUI itemsText;

    [System.Serializable]
    public class ServerItems  
    {
        public int B1, B2, B3, C1, C2, D1, D2, D3;
    }
    [System.Serializable]
    public class InventoryUser  // respuesta server
    {
        public float dinero;
        public ServerItems inventario;
    }

    void Start()
    {
        input = GetComponent<InputManager>();
        panel.SetActive(false);
        SetupSlots();
        StartCoroutine(GetRequest(uri + "/user/" + username));
    }

    void Update()
    {
        //if (Keyboard.current.tabKey.wasPressedThisFrame && isOpen == false && input.enabled)
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame && isOpen == false && input.enabled)
        {
            isOpen = true;
            panel.SetActive(true);
            input.enabled = false;
        }
        //else if (Keyboard.current.tabKey.wasPressedThisFrame && isOpen == true)
        else if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame && isOpen == true)
        {
            isOpen = false;
            panel.SetActive(false);
            input.enabled = true;
        }

        if (isOpen) Refresh();
    }

    void Refresh()
    {
        itemsText.text = "Monedas: " + coins;

        int slot = 0;
        foreach (Item item in InventoryItems)
        {
            if (item.count <= 0) continue;
            if (slot >= grid.childCount) break;

            Transform hueco = grid.GetChild(slot);
            Image icon = hueco.Find("Icon").GetComponent<Image>();
            icon.sprite = item.icon;
            icon.enabled = true;                    // se ve el icono
            hueco.Find("Count").GetComponent<TMP_Text>().text = "x" + item.count;
            if (slotBackgrounds[slot] != null)
            {
                slotBackgrounds[slot].color =
                    item.id == SelectedItemId
                    ? selectedColor
                    : originalColors[slot];
            }
            slot++;
        }

        for (int i = slot; i < grid.childCount; i++)
        {
            if (slotBackgrounds[i] != null)
                slotBackgrounds[i].color = originalColors[i];
            Transform hueco = grid.GetChild(i);
            hueco.Find("Icon").GetComponent<Image>().enabled = false;   // hueco vac�o
            hueco.Find("Count").GetComponent<TMP_Text>().text = "";
        }
    }

    public void Add(string id)      // recorro los objetos hasta encontrar el id que quiero y le sumo 1.
    {
        foreach (Item item in InventoryItems)
            if (item.id == id)
            {
                item.count++;
                return;
            }
    }

    public bool Remove(string id)
    {
        return Remove(id, true);
    }

    public bool Remove(string id, bool syncWithServer)
    {
        foreach (Item item in InventoryItems)
        {
            if (item.id == id && item.count > 0)
            {
                item.count--;

                if (syncWithServer)
                {
                    StartCoroutine(RemoveItem(id));
                }

                return true;
            }
        }

        return false;
    }

    public void SelectSlot(int slotIndex)
    {
        if (!isOpen)
            return;

        int slot = 0;

        foreach (Item item in InventoryItems)
        {
            if (item.count <= 0)
                continue;

            if (slot == slotIndex)
            {
                SelectedItemId = item.id;

                Debug.Log("Objeto seleccionado: " + item.name +
                          " ID: " + item.id);

                Refresh();
                return;
            }

            slot++;
        }
    }

    void SetupSlots()
    {
        slotBackgrounds = new Image[grid.childCount];
        originalColors = new Color[grid.childCount];

        for (int i = 0; i < grid.childCount; i++)
        {
            int slotIndex = i;

            Transform hueco = grid.GetChild(i);

            Image background = hueco.GetComponent<Image>();

            slotBackgrounds[i] = background;

            if (background != null)
                originalColors[i] = background.color;

            Button button = hueco.GetComponent<Button>();

            if (button == null)
            {
                button = hueco.gameObject.AddComponent<Button>();
                button.targetGraphic = background;
                button.transition = Selectable.Transition.None;
            }

            button.onClick.AddListener(() => SelectSlot(slotIndex));
        }
    }

    IEnumerator RemoveItem(string id)
    {
        string url = uri + "/user/" + username + "/item/" + id + "/quitar";
        using (UnityWebRequest www = UnityWebRequest.Post(url, "", "application/json"))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
                Debug.LogError(www.error);
        }
    }

    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            yield return webRequest.SendWebRequest();

            string[] pages = uri.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {

                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    Debug.Log(pages[page] + ":\nReceived: " + webRequest.downloadHandler.text);
                    InventoryUser user = JsonUtility.FromJson<InventoryUser>(webRequest.downloadHandler.text);
                    coins = user.dinero;
                    InventoryItems[0].count = user.inventario.B1;   // botiqun
                    InventoryItems[1].count = user.inventario.B2;   // granada
                    InventoryItems[2].count = user.inventario.B3;   // granada de humo
                    InventoryItems[3].count = user.inventario.C1;   // espada
                    InventoryItems[4].count = user.inventario.C2;   // cargador
                    InventoryItems[5].count = user.inventario.D1;   // mejora de linterna
                    InventoryItems[6].count = user.inventario.D2;   // pistola laser
                    InventoryItems[7].count = user.inventario.D3;   // gafas nocturnas
                    break;
            }
        }
    }
}