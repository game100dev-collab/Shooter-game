using System;
using UnityEngine;

public class MissionObject_HuntTarget : MonoBehaviour
{
    public static event Action OnTargetKilled;

    public void InvoKeOnTargetKilled() => OnTargetKilled?.Invoke();
}
