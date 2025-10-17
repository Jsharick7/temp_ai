using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SubMenuNav : MonoBehaviour
{

    private Button cancelButton;

    private void Start()
    {
        cancelButton = GameObject.FindWithTag("CancelButton").GetComponent<Button>();
        cancelButton.onClick.AddListener(Actions.ClickCancelButton);
    }



}
