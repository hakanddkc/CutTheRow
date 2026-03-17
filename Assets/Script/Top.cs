using System.Collections.Generic;
using UnityEngine;

public class Top : MonoBehaviour
{

    public Dictionary<string, HingeJoint2D> HingeKontrol = new Dictionary<string, HingeJoint2D>();
    public void SonZinciriBagla(Rigidbody2D SonZincir,string HingeAdi)
    {
        HingeJoint2D Joint = gameObject.AddComponent<HingeJoint2D>();
        HingeKontrol.Add(HingeAdi, Joint);
        Joint.autoConfigureConnectedAnchor = false;
        Joint.connectedBody = SonZincir;
        Joint.anchor = Vector2.zero;
        Joint.connectedAnchor = new Vector2(0f, -.2f);
    }
}
