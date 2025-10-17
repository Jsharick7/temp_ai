using System;
using UnityEngine;

public static class Actions
{
    public static event Action<Transform> EnemyDeath;

    public static void TriggerEnemyDeath(Transform enemyTransform)
    {
        EnemyDeath?.Invoke(enemyTransform);
    }

    public static event Action OnSubMenuNavCancelClicked;

    public static void ClickCancelButton()
    {
        OnSubMenuNavCancelClicked?.Invoke();
    }
}
