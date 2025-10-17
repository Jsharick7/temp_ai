using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class VCFree : MonoBehaviour
{
    private float cameraRotationSpeed = 50f;
    private CinemachineVirtualCamera VC;
    private Transform hero;
    private Transform camPivot; //Camera must be a child of this object. This object must have CamPivot script on it. 

    // Start is called before the first frame update
    void Start()
    {
        VC = GetComponent<CinemachineVirtualCamera>();
        camPivot = GameObject.FindGameObjectWithTag("CamPivot").transform;
    }

    public float distance = 10f; // Distance of the camera from the hero
    public float rotationSpeed = 100f; // Speed of camera rotation

    private float currentAngle = 0f; // Angle around the hero

    void Update()
    {

        float inputVal = Input.GetAxis("Mouse X");
        float horizontalInput = (Mathf.Abs(inputVal) > 0.05f) ? inputVal * cameraRotationSpeed * Time.deltaTime : 0;
        transform.RotateAround(camPivot.position, Vector3.up, horizontalInput);


        //Vector3 horizontalOffset = -transform.forward * currentZoom;
        //horizontalOffset += transform.right * xCameraOffset;
        //Vector3 targetPosition = camPivot.position + horizontalOffset;

        //targetPosition.y = transform.position.y; // Preserve the original Y position of the camera           
        //transform.position = targetPosition;

        //Vector3 currentRotation = transform.eulerAngles;
        //currentRotation.x = currentTilt;
        //transform.eulerAngles = currentRotation;
    }

}
