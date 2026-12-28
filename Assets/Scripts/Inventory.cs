using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;


public class Inventory : MonoBehaviour
{
    public GameObject panel;
    private InputManager input;
    private bool isOpen;

    public float coins;
    //public string uri = "http://localhost:8080/dsaApp";  // por ahora (he tenido que crear tunel)
    [System.NonSerialized] public string uri = "https://dsa2.upc.edu/dsaApp";  
    public string username = "ElChavalPeca";   // de prueba

    [System.Serializable]
    public class Item
    {
        public string name;     // lo que se veMe espero?
        public string id;       // código de la tienda
        public int count;       // cuántos tengo
    }

    public Item[] items;
    public TextMeshProUGUI itemsText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<InputManager>();
        panel.SetActive(false);
        StartCoroutine(GetRequest(uri + "/user/" + username));
    }

    // Update is called once per frame
    void Update()
    {
        if ((Keyboard.current.tabKey.wasPressedThisFrame) && (isOpen == false) && input.enabled)
        {
            isOpen = true;
            panel.SetActive(isOpen);
            input.enabled = false;      // apago los controles
        }
        else if ((Keyboard.current.tabKey.wasPressedThisFrame) && (isOpen == true))
        {
            isOpen = false;
            panel.SetActive(isOpen);
            input.enabled = true;       // los enciendo
        }

        if (isOpen) Refresh();
    }

    void Refresh()
    {
        itemsText.text = "";
        foreach (Item item in items)
            if (item.count > 0)
                itemsText.text += item.name + " x" + item.count + "\n";
    }
    IEnumerator GetRequest(string uri)  // https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/networking/unitywebrequest/get
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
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
                    coins = JsonUtility.FromJson<ShopUser>(webRequest.downloadHandler.text).dinero;
                    break;
            }
        }
    }
}
