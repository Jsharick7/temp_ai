using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpin : MonoBehaviour
{
    public bool upAndDown = false;
    public bool spin = true;
    private bool down = false;
    private float timer = 0;
    Transform itemTransform;
    public float range = 1;


    // Start is called before the first frame update
    void Start()
    {
        itemTransform = transform;
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 1) { down = !down; timer = 0; }
        if(spin)
        {
            SpinItem();
        }

        if (upAndDown)
        {
            moveUpAndDown();
        }
    }
    void moveUpAndDown()
    {
        if(down)
        {
            itemTransform.position -= new Vector3(0, .01f*range, 0);
        }
        else
        {
            itemTransform.position += new Vector3(0, .01f*range, 0);
        }
    }
    void SpinItem()
    {
        itemTransform.Rotate(0, 1, 0);
    }
}
