using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json.Linq;

public class TrackListLoader : MonoBehaviour
{
    //public string API_URL = "http://localhost:8080/dsaApp/tracks";
    [System.NonSerialized] public string API_URL = "https://dsa2.upc.edu/dsaApp/product";


    public TextMeshProUGUI container;

    [Header("Panell (Canvas en World Space)")]
    public GameObject panel;
    public float height = 2f;
    public bool faceCamera = true;

    private bool loading = false;

    private void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    private void LateUpdate()
    {
        if (panel == null || !panel.activeSelf) return;

        panel.transform.position = transform.position + Vector3.up * height;

        if (faceCamera && Camera.main != null)
        {
            Vector3 dir = panel.transform.position - Camera.main.transform.position;
            dir.y = 0; 
            if (dir.sqrMagnitude > 0.001f)
                panel.transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    // Aquesta és la funció que s'ha d'afegir a "On Interact ()" del cub.
    // 1a interacció: mostra el panell i carrega els products.
    // 2a interacció: amaga el panell.
    public void FetchProducts()
    {
        if (panel != null && panel.activeSelf)
        {
            panel.SetActive(false);
            return;
        }

        if (panel != null) panel.SetActive(true);
        if (!loading) StartCoroutine(FetchProductsCoroutine());
    }

    private IEnumerator FetchProductsCoroutine()
    {
        loading = true;
        container.text = "<color=#333333>Loading products...</color>";

        using (UnityWebRequest response = UnityWebRequest.Get(API_URL))
        {
            yield return response.SendWebRequest();

            if (response.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error al cargar products: " + response.error);
                container.text = "<color=red><align=center>No se pudo conectar con la API en "
                                 + API_URL + "</align></color>";
            }
            else
            {

                string json = "{\"products\":" + response.downloadHandler.text + "}";
                ProductList data = JsonUtility.FromJson<ProductList>(json);

                // container.innerHTML = "";
                string html = "<size=130%><b><color=#007BFF>List of Products</color></b></size>\n\n";

                
                foreach (Product product in data.products)
                {
                    string name = string.IsNullOrEmpty(product.name) ? "Unknown Product" : product.name;
                    string price = product.price.ToString("0.##");
                    string id = product.id == null ? "" : product.id.ToUpper();

                    html += "<size=120%><b><color=#1A1A1A>" + name + "</color></b></size>\n";
                    html += "<color=#666666>" + price + " coins</color>\n";
                    html += "<size=70%><color=#888888><mark=#F0F2F5AA> REF: " + id
                            + " </mark></color></size>\n\n";
                }

                container.text = html;
            }
        }

        loading = false;
    }
}

[System.Serializable]
public class Product
{
    public string id;
    public string name;
    public float price;
}

[System.Serializable]
public class ProductList
{
    public Product[] products;
}