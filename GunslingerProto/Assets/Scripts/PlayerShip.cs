using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.Collections;
using UnityEngine;

public class PlayerShip : MonoBehaviour
{
    private Rigidbody m_RB;
    [SerializeField] private float m_Speed = 10f;
    [SerializeField] private float m_UseRate = 1f;

    [SerializeField] private float m_MaxFuel = 500f;

    [SerializeField] private float m_CurrFuel;

    public static PlayerShip ship = null;

    public bool disableMovement = false;
    
    private void Awake()
    {
        if (ship == null)
        {
            ship = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        m_RB = GetComponent<Rigidbody>();
        m_CurrFuel = m_MaxFuel;
    }

    // Update is called once per frame
    void Update()
    {
        if(disableMovement)
            return;
        
        Vector3 dir = Vector3.zero;
        bool useFuel = false;
        //Movement
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            dir += Vector3.forward * m_Speed;
            useFuel = true;
        }

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            dir += Vector3.forward * -m_Speed;
            useFuel = true;
        }

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            dir += Vector3.right * -m_Speed;
            useFuel = true;
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            dir += Vector3.right * m_Speed;
            useFuel = true;
        }

        m_RB.AddForce(dir * Time.deltaTime);

        //Rotate ship
        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                Time.deltaTime
            );
        }

        //Use fuel
        if (useFuel)
        {
            m_CurrFuel -= m_UseRate * Time.deltaTime;
            if (m_CurrFuel <= 0f)
            {
                Debug.Log("Out of fuel");
                m_CurrFuel = 0f;
            }
        }
    }

    private bool Refuel(float inAmount)
    {
        m_CurrFuel += inAmount;
        if (m_CurrFuel > m_MaxFuel)
        {
            m_CurrFuel = m_MaxFuel;
            Debug.Log("Finished refueling");
            return true;
        }
        return false;
    }
    /*
     * x,y movement
     * jump
     * drones
     * scan
     * landing
     * leaving local cluster
     */
}
