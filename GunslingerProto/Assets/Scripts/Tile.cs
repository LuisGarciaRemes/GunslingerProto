using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
   [SerializeField] private bool m_isVacant = true;
   [SerializeField] private bool m_isFriendly = true;
   [SerializeField] private GameObject occupyingObject;
    // Start is called before the first frame update

    private void Start()
    {
        if(occupyingObject)
        {
            m_isVacant = false;
        }
    }

    public bool IsVacant()
    {
        return m_isVacant;
    }

    public bool IsFriendly()
    {
        return m_isFriendly;
    }

    public void SetOccupyingObject(GameObject i_object)
    {
        occupyingObject = i_object;
        if (i_object)
        {
            m_isVacant = false;
        }
        else
        {
            m_isVacant = true;
        }
    }

    public GameObject GetOccupyingObject()
    {
        return occupyingObject;
    }

}
