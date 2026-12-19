using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilitySlotUI : MonoBehaviour
{
    [Header("Data Source")]
    [SerializeField] private AbilitySlot targetSlot;
    [SerializeField] private PlayerVitals playerVitals;

    [Header("UI Elements")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Image cooldownFillImage;
    [SerializeField] private TextMeshProUGUI cooldownText;
    [SerializeField] private TextMeshProUGUI keyHintText;
    [SerializeField] private CanvasGroup slotCanvasGroup;

    [Header("Visual Tuning")]
    [SerializeField] private float readyAlpha = 1f;
    [SerializeField] private float unavailableAlpha = 0.55f;

    private void OnEnable()
    {
        if (targetSlot != null)
        {
            targetSlot.OnStateChanged += HandleStateChanged;
            targetSlot.OnCooldownUpdated += HandleCooldownUpdated;
        }

        if (playerVitals != null)
        {
            playerVitals.OnVitalsChanged += HandleVitalsChanged;
        }

        InitializeDisplay();
    }

    private void OnDisable()
    {
        if (targetSlot != null)
        {
            targetSlot.OnStateChanged -= HandleStateChanged;
            targetSlot.OnCooldownUpdated -= HandleCooldownUpdated;
        }

        if (playerVitals != null)
        {
            playerVitals.OnVitalsChanged -= HandleVitalsChanged;
        }
    }

    private void InitializeDisplay()
    {
        if (targetSlot == null || targetSlot.Definition == null) return;

        if (iconImage != null && targetSlot.Definition.icon != null)
        {
            iconImage.sprite = targetSlot.Definition.icon;
        }

        if (keyHintText != null)
        {
            keyHintText.text = FormatKeyName(targetSlot.Definition.activationKey);
        }

        RefreshAvailabilityVisuals();
        UpdateCooldownVisuals(targetSlot.RemainingCooldown, targetSlot.NormalizedRemaining);
    }

    private void HandleStateChanged(AbilitySlot slot, AbilityState newState)
    {
        RefreshAvailabilityVisuals();
    }

    private void HandleCooldownUpdated(AbilitySlot slot, float remaining, float normalized)
    {
        UpdateCooldownVisuals(remaining, normalized);
    }

    private void HandleVitalsChanged()
    {
        RefreshAvailabilityVisuals();
    }

    private void UpdateCooldownVisuals(float remaining, float normalized)
    {
        if (cooldownFillImage != null)
        {
            cooldownFillImage.fillAmount = normalized;
            cooldownFillImage.enabled = normalized > 0f;
        }

        if (cooldownText != null)
        {
            bool showTimer = remaining > 0f;
            cooldownText.enabled = showTimer;
            if (showTimer)
            {
                cooldownText.text = remaining >= 1f
                    ? $"{Mathf.CeilToInt(remaining)}"
                    : $"{remaining:F1}";
            }
        }
    }

    private void RefreshAvailabilityVisuals()
    {
        if (targetSlot == null || targetSlot.Definition == null || slotCanvasGroup == null) return;

        bool isReady = targetSlot.State == AbilityState.Ready;
        bool isAlive = playerVitals == null || playerVitals.IsAlive;
        bool hasResource = playerVitals == null || playerVitals.HasEnoughResource(targetSlot.Definition.resourceCost);

        bool canActivate = isReady && isAlive && hasResource;
        slotCanvasGroup.alpha = canActivate ? readyAlpha : unavailableAlpha;
    }

    private string FormatKeyName(KeyCode key)
    {
        string raw = key.ToString();
        return raw.StartsWith("Alpha") ? raw.Replace("Alpha", "") : raw;
    }
}
