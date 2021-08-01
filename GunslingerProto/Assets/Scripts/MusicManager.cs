using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager m_instance;
    private AudioSource source;
    [SerializeField] private AudioClip m_singleRifle;
    [SerializeField] private AudioClip m_multiShot;
    [SerializeField] private AudioClip m_explosion;
    [SerializeField] private AudioClip m_warning;
    [SerializeField] private float vol;

    private void Awake()
    {
        if (m_instance == null)
        {
            m_instance = this;
        }
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        source = gameObject.GetComponent<AudioSource>();
    }

    public void PlaySingleRifle()
    {
        source.PlayOneShot(m_singleRifle,vol);
    }

    public void PlayMultiShot ()
    {
        source.PlayOneShot(m_multiShot, vol);
    }

    public void PlayExplosion()
    {
        source.PlayOneShot(m_explosion, vol);
    }

    public void PlayWarning()
    {
        source.PlayOneShot(m_warning, vol);
    }
}