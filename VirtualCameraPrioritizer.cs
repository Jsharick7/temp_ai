using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using System.Linq;

public static class VirtualCameraPrioritizer
{
    private static CinemachineVirtualCamera[] camsArr;


    public static void InitializeCamsArr()
    {
        camsArr = GameObject.FindObjectsOfType<CinemachineVirtualCamera>();

    }

    public static void SetCameraTargets(Transform heroTransform)
    {
        if (camsArr != null)
        {
            foreach (CinemachineVirtualCamera cam in camsArr)
            {
                cam.Follow = heroTransform;
                cam.LookAt = heroTransform;
            }
        }
    }
    public static void SetPriority(CinemachineVirtualCamera cam)
    {
        if (camsArr != null)
        {
            foreach (CinemachineVirtualCamera vc in camsArr)
            {
                vc.Priority = 0;
            }
            cam.Priority = 1;
        }

    }

    public static CinemachineVirtualCamera GetPriorityCamera()
    {
        return camsArr.FirstOrDefault(vc => vc.Priority == 1);
    }


}
