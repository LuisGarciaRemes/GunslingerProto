using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicRenderOrder : MonoBehaviour
{
    public void SetRenderOrder()
    {
        GetComponent<SpriteRenderer>().sortingOrder = (int) (transform.position.y * -10);
    }
}
