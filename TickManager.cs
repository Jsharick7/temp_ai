using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TickManager : MonoBehaviour
{
    List<ITickable> tickables = new List<ITickable>();
    private static TickManager instance;
    
    public static TickManager Instance
    {
        get
        {
            if (instance == null)
            {
                var obj = new GameObject("TickManager");
                instance = obj.AddComponent<TickManager>();
                DontDestroyOnLoad(obj);
            }
            return instance;
        }
    }

    public void registerTickable(ITickable t)
    {
        if (!tickables.Contains(t))
        {
            tickables.Add(t);
        }
    }
    public void unregisterTickable(ITickable t)
    {
        if (tickables.Contains(t))
        {
            tickables.Remove(t);
        }
    }
    private void Update()
    {
        foreach (var tickable in tickables)
        {
            tickable.Tick(Time.deltaTime);
        }
    }
}


