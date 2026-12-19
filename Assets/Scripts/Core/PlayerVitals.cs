using System;
using UnityEngine;

public class PlayerVitals : MonoBehaviour
{
    [Header("State")]
    [SerializeField] private bool isAlive = true;

    [Header("Resource (Mana / Energy)")]
    [SerializeField] private float maxResource = 100f;
    [SerializeField] private float currentResource = 100f;

    public bool IsAlive => isAlive;
    public float CurrentResource => currentResource;
    public float MaxResource => maxResource;

    public event Action OnVitalsChanged;

    public bool HasEnoughResource(float cost)
    {
        return currentResource >= cost;
    }

    public bool TrySpendResource(float cost)
    {
        if (!isAlive) return false;
        if (cost < 0f) return false;
        if (!HasEnoughResource(cost)) return false;

        currentResource -= cost;
        OnVitalsChanged?.Invoke();
        return true;
    }

    public void ToggleAlive()
    {
        isAlive = !isAlive;
        Debug.Log($"[Vitals] Player alive state set to: {isAlive}");
        OnVitalsChanged?.Invoke();
    }

    public void RestoreFull()
    {
        isAlive = true;
        currentResource = maxResource;
        Debug.Log($"[Vitals] Reset — Alive: {isAlive}, Resource: {currentResource}/{maxResource}");
        OnVitalsChanged?.Invoke();
    }
}
