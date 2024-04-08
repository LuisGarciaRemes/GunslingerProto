using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SystemBounds : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Exiting System");
    }
}
