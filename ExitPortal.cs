using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitPortal : MonoBehaviour
{
    ParticleSystem particles;
    float exitTime = 0;
    bool exitActive = false;
    List<GameObject> playersInExit = null;
    int totalPlayers = 0;
    bool levelComplete = false;

    void Awake()
    {
        particles = GetComponent<ParticleSystem>();
        particles.Stop();
        totalPlayers = GameObject.FindGameObjectsWithTag("Player").Length;
        playersInExit = new List<GameObject>();
    }

    void Update()
    {
        if(playersInExit.Count == totalPlayers)
        {
            exitActive = true;
        }
        else
        {
            exitActive = false;
        }
        if(exitActive)
        {
            exitTime += Time.deltaTime;
            particles.Play();
        }
        else
        {
            exitTime = 0;
            particles.Stop();
        }

        if(exitTime >= 5 & !levelComplete)
        {
            levelComplete = true;
            LevelCompleted();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player") && !playersInExit.Contains(other.gameObject))
        {
            playersInExit.Add(other.gameObject);
            Debug.Log("Player Entered. Total Players = " + playersInExit.Count + "/" + totalPlayers);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        
        if (other.transform.CompareTag("Player") && playersInExit.Contains(other.gameObject))
        {
            playersInExit.Remove(other.gameObject);
            Debug.Log("Player Left. Total Players = " + playersInExit.Count + "/" + totalPlayers);

        }
    }

    void LevelCompleted()
    {
        Debug.Log("LEVEL COMPLETE");
    }
}
