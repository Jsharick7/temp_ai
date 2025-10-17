using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/VCSpecialTrackSO", order = 1)]
public class VCSpecialTrackSO : ScriptableObject
{
    public CinemachineSmoothPath smoothPath;
    public ArrayList[] timings;

}
