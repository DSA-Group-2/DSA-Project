using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class ShopProduct : Interactable
{
    private string productId;
    private VendingMachine machine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()   // para que el nombre de la tienda coincida con el modelo child de maquina
    {
        string[] parts = name.Split('_');
        productId = parts[0];
        promptMessage = "Comprar " + parts[1];
        machine = transform.parent.GetComponentInChildren<VendingMachine>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected override void Interact()
    {
        StartCoroutine(Upload());
    }

    IEnumerator Upload()  // https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/networking/unitywebrequest/post
    {
        string json = "{\"dni\":\"" + machine.username + "\",\"productList\":{\"" + productId + "\":1}}";
        using (UnityWebRequest www = UnityWebRequest.Post(machine.uri + "/user/order", json, "application/json"))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                Debug.Log("Comprado: " + productId);
                machine.LoadCoins();
            }
        }
    }

}
