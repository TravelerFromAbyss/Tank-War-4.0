using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraTargetManager : MonoBehaviour
{
    // Values
    [Header("tracking")]
    public CinemachineTargetGroup targetGroup;

    public float playerWeight = 5;
    public float playerRadius = 30;
    
    public void RemoveTarget(Transform target)
    {
        if (targetGroup == null) return;

        // Make a new list without the target
        var targets = new List<CinemachineTargetGroup.Target>(targetGroup.m_Targets);
        targets.RemoveAll(t => t.target == target);

        // Assign back
        targetGroup.m_Targets = targets.ToArray();
    }

    // Optional: Call this to add a target
    public void AddTarget(Transform target, float weight = 1f, float radius = 2f)
    {
        if (targetGroup == null) return;

        var targets = new List<CinemachineTargetGroup.Target>(targetGroup.m_Targets)
        {
            new() { target = target, weight = weight, radius = radius }
        };

        targetGroup.m_Targets = targets.ToArray();
    }
}
