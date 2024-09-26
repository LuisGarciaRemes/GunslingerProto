using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Satelite : MonoBehaviour
{
    [SerializeField] private Orbit m_Orbit;
    [SerializeField] private float m_ApproachDistance = 2f;
    [SerializeField] private float m_RotateSpeed = 2f;
    public float approachDistance => m_ApproachDistance;
    public Orbit orbit => m_Orbit;
}
