using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySFX : MonoBehaviour
{
    [SerializeField]
    private AudioClip stomp;
    [SerializeField]
    private AudioClip roar;
    [SerializeField]
    private AudioClip attack1;
    private AudioSource audioSource;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Stomp()
    {
        audioSource.clip = stomp;
        audioSource.Play();
    }
    public void Roar()
    {
        audioSource.clip = roar;
        audioSource.Play();
    }
    public void Attack1()
    {
        audioSource.clip = attack1;
        audioSource.Play();
    }
}
