using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Top _Top;
    [SerializeField] private GameObject[] IP_merkezleri;
    [SerializeField] private int ToplamTopSayisi;
    [SerializeField] private int DevrilmesiGerekenObjeSayisi;
    void Update()
    {
        if(Input.GetMouseButton(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if(hit.collider != null){
            if(hit.collider.CompareTag("Merkez_1"))
            {
                ZincirTeknikislem(hit,"Merkez_1");
            }
            else if(hit.collider.CompareTag("Merkez_2"))
            {
                ZincirTeknikislem(hit,"Merkez_2");
            }
            else if(hit.collider.CompareTag("Merkez_3"))
            {
                ZincirTeknikislem(hit,"Merkez_3");
            }
            else if(hit.collider.CompareTag("Merkez_4"))
            {
                ZincirTeknikislem(hit,"Merkez_4");
            }
            else if(hit.collider.CompareTag("Merkez_5"))
            {
                ZincirTeknikislem(hit,"Merkez_5");
            }
        }
    }
}

    void ZincirTeknikislem(RaycastHit2D hit,string HingeAdi)
    {
                hit.collider.gameObject.SetActive(false);

                foreach (var item in IP_merkezleri)
                {
                    if(item.GetComponent<Ip_Yonetimi>().HingeAdi == HingeAdi)
                    {
                        foreach (var item2 in item.GetComponent<Ip_Yonetimi>().BaglantiHavuzu)
                        {
                            item2.SetActive(false);
                        }
                    }
                }
        }
    
    public void TopDustu()
    {
        ToplamTopSayisi--;
        if(ToplamTopSayisi==0)
        {
            if(DevrilmesiGerekenObjeSayisi>0)
            {
                Debug.Log("Kaybettin");
            }
            else if(DevrilmesiGerekenObjeSayisi==0)
            {
                Debug.Log("Kazandin");
            }
            else
            {
                if(DevrilmesiGerekenObjeSayisi==0)
                {
                    Debug.Log("Kazandin");
                }
            }
        }
    }
    public void HedefObjeDustu()
    {
        DevrilmesiGerekenObjeSayisi--;
        if(ToplamTopSayisi==0 && DevrilmesiGerekenObjeSayisi==0)
        {
            
            Debug.Log("Kazandin");
            }
            else if(ToplamTopSayisi==0 &&DevrilmesiGerekenObjeSayisi>0)
            {
            Debug.Log("Kaybettin");
        }
    }
}