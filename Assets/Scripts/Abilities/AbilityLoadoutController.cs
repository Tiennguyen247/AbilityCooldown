using System.Collections.Generic;
using UnityEngine;

public class AbilityLoadoutController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerVitals playerVitals;
    [SerializeField] private List<AbilitySlot> abilitySlots = new List<AbilitySlot>();

    [Header("Testing Keys")]
    [SerializeField] private KeyCode resetKey = KeyCode.R;
    [SerializeField] private KeyCode toggleAliveKey = KeyCode.K;

    private void Update()
    {
        if (Input.GetKeyDown(resetKey))
        {
            ResetPrototype();
            return;
        }

        if (Input.GetKeyDown(toggleAliveKey) && playerVitals != null)
        {
            playerVitals.ToggleAlive();
            return;
        }

        for (int i = 0; i < abilitySlots.Count; i++)
        {
            AbilitySlot slot = abilitySlots[i];
            if (slot == null || slot.Definition == null) continue;

            if (Input.GetKeyDown(slot.Definition.activationKey))
            {
                if (!slot.TryActivate(playerVitals, out string reason))
                {
                    Debug.LogWarning($"[Blocked] {reason}");
                }
            }
        }
    }

    public void ResetPrototype()
    {
        if (playerVitals != null)
        {
            playerVitals.RestoreFull();
        }

        for (int i = 0; i < abilitySlots.Count; i++)
        {
            if (abilitySlots[i] != null)
            {
                abilitySlots[i].ResetSlot();
            }
        }

        Debug.Log("[Reset] Prototype reset — all abilities Ready.");
    }
}
