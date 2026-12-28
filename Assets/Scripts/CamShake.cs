using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamShake : MonoBehaviour
{
    public Vector2 val;
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.GetComponent<playerMove>())
        {
            other.gameObject.GetComponent<playerMove>().ShakeCam(val);
        }
    }
}
