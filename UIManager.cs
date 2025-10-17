using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI SpiritShardsScore;
    [SerializeField] private TextMeshProUGUI GoldScore;
    [SerializeField] public GameObject crosshair;
    [SerializeField] private PickupDisplay pickupDisplay;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private GameObject ActionButton;
    private Vector3 crosshairHitPoint;
    private VirtualCameraManager VcManager;

    // Start is called before the first frame update
    void Start()
    {
        VcManager = Camera.main.transform.GetComponentInChildren<VirtualCameraManager>();
        crosshair.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCrosshairPosition();
    }


    private void UpdateCrosshairPosition()
    {
        Transform targetEnemy = VcManager?.GetCurrentLockOnTarget();
        if (targetEnemy != null)
        {
            bool isDead = targetEnemy.gameObject.GetComponent<EnemyHealth>().GetIsDead();
            if (!isDead)
            {
                Transform targetArea = targetEnemy.Find("TargetArea").transform;
                Vector3 screenPosition = Camera.main.WorldToScreenPoint(targetArea != null ? targetArea.position : targetEnemy.position);
                crosshair.transform.position = screenPosition;
            }
            else
            {
                SetCrosshairActive(false);
            }
        }
    }

    public void SetCrosshairActive(bool value)
    {
        //call right away to prevent jumping
        if (value)
        {
            UpdateCrosshairPosition();
        }
        crosshair.SetActive(value);
    }

    public void updateScore(int ssScore, int goldScore, int sealScores)
    {
        SpiritShardsScore.text = "Spirits: " + ssScore.ToString();
        GoldScore.text = "Gold: " + goldScore.ToString();
    }
    public void DisplayItem(CollectibleType item, int QTY)
    {
        pickupDisplay.PickUpCollected(item, 1);

    }

    public GameObject GetActionButton()
    {
        return ActionButton;
    }
}
