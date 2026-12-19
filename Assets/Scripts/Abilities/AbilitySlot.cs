using System;
using UnityEngine;

public enum AbilityState
{
    Ready,
    Active,
    OnCooldown
}

public class AbilitySlot : MonoBehaviour
{
    [SerializeField] private AbilityDefinition definition;

    private AbilityState state = AbilityState.Ready;
    private float cooldownEndTime;

    public AbilityDefinition Definition => definition;
    public AbilityState State => state;

    public float RemainingCooldown
    {
        get
        {
            if (state != AbilityState.OnCooldown) return 0f;
            return Mathf.Max(0f, cooldownEndTime - Time.time);
        }
    }

    public float NormalizedRemaining
    {
        get
        {
            if (definition == null || definition.cooldownDuration <= 0f) return 0f;
            return RemainingCooldown / definition.cooldownDuration;
        }
    }

    public event Action<AbilitySlot, AbilityState> OnStateChanged;
    public event Action<AbilitySlot, float, float> OnCooldownUpdated; // (slot, remaining, normalized)

    private void Update()
    {
        if (state != AbilityState.OnCooldown) return;

        float remaining = RemainingCooldown;

        if (remaining <= 0f)
        {
            SetState(AbilityState.Ready);
            OnCooldownUpdated?.Invoke(this, 0f, 0f);
            Debug.Log($"[Ready] {definition.abilityName} is available again.");
            return;
        }

        OnCooldownUpdated?.Invoke(this, remaining, NormalizedRemaining);
    }

    public bool TryActivate(PlayerVitals vitals, out string failureReason)
    {
        failureReason = string.Empty;

        if (definition == null)
        {
            failureReason = "No AbilityDefinition assigned.";
            return false;
        }

        if (vitals == null || !vitals.IsAlive)
        {
            failureReason = $"Player cannot use {definition.abilityName} while dead.";
            return false;
        }

        if (state != AbilityState.Ready)
        {
            failureReason = $"{definition.abilityName} is on cooldown ({RemainingCooldown:F1}s left).";
            return false;
        }

        if (!vitals.HasEnoughResource(definition.resourceCost))
        {
            failureReason = $"Not enough resource for {definition.abilityName} " +
                            $"(Need {definition.resourceCost}, Have {vitals.CurrentResource}).";
            return false;
        }

        if (!vitals.TrySpendResource(definition.resourceCost))
        {
            failureReason = $"Failed to spend resource for {definition.abilityName}.";
            return false;
        }

        // Instant-cast Active moment, immediately followed by OnCooldown
        SetState(AbilityState.Active);
        Debug.Log($"[Activated] {definition.abilityName} (Cost: {definition.resourceCost}, CD: {definition.cooldownDuration}s)");

        cooldownEndTime = Time.time + definition.cooldownDuration;
        SetState(AbilityState.OnCooldown);
        OnCooldownUpdated?.Invoke(this, definition.cooldownDuration, 1f);
        return true;
    }

    public void ResetSlot()
    {
        cooldownEndTime = 0f;
        SetState(AbilityState.Ready);
        OnCooldownUpdated?.Invoke(this, 0f, 0f);
    }

    private void SetState(AbilityState newState)
    {
        if (state == newState) return;
        state = newState;
        OnStateChanged?.Invoke(this, state);
    }
}
