using UnityEngine;

public class Ip_Yonetimi : MonoBehaviour
{
    public Rigidbody2D Ilk_Kanca;
    [SerializeField]private Top _Top;
    [SerializeField]private int BaglantiSayisi = 5;
    [SerializeField]private GameObject BaglantiPrefab;
    public GameObject[] BaglantiHavuzu;
    public string HingeAdi;


    void Start()
    {
        Ip_Olustur();
    }

    void Ip_Olustur()
    {
        Rigidbody2D OncekiBaglanti = Ilk_Kanca;

        for (int i = 0; i < BaglantiSayisi; i++)
        {
            BaglantiHavuzu[i].SetActive(true);

            HingeJoint2D Joint = BaglantiHavuzu[i].GetComponent<HingeJoint2D>();
            Joint.connectedBody = OncekiBaglanti;

            Joint.autoConfigureConnectedAnchor = false;
            Joint.anchor = new Vector2(0f, 0f);
            Joint.connectedAnchor = new Vector2(0.2f, 0.02f);

            if (i < BaglantiSayisi - 1)
            {
                OncekiBaglanti = BaglantiHavuzu[i].GetComponent<Rigidbody2D>();
            }
            else
            {
                _Top.SonZinciriBagla(BaglantiHavuzu[i].GetComponent<Rigidbody2D>(), HingeAdi);
            }
        }
    }
}