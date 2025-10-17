using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGeneralInit : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<EnemyController>().InitializeValues(null);
    }
}
