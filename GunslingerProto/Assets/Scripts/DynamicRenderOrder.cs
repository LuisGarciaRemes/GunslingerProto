using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicRenderOrder : MonoBehaviour
{
    public void SetRenderOrder(float yOffset)
    {
        GetComponent<SpriteRenderer>().sortingOrder = (int) ((transform.position.y + yOffset )* -10);
    }
}
