using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaticRenderOrder : MonoBehaviour
{
    [SerializeField] private bool m_3D = false;

    void Start()
    {
        if (m_3D)
        {
            GetComponent<SpriteRenderer>().sortingOrder =(int) (transform.position.z * -10); 
        }
        else
        {
            GetComponent<SpriteRenderer>().sortingOrder =(int) (transform.position.y * -10);
        }
    }

}
