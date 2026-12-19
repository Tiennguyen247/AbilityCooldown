using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceBarUI : MonoBehaviour
{
    [SerializeField] private PlayerVitals playerVitals;
    [SerializeField] private Slider resourceSlider;
    [SerializeField] private TextMeshProUGUI statusText;

    private void OnEnable()
    {
        if (playerVitals != null)
        {
            playerVitals.OnVitalsChanged += Refresh;
        }
        Refresh();
    }

    private void OnDisable()
    {
        if (playerVitals != null)
        {
            playerVitals.OnVitalsChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        if (playerVitals == null) return;

        if (resourceSlider != null)
        {
            resourceSlider.maxValue = playerVitals.MaxResource;
            resourceSlider.value = playerVitals.CurrentResource;
        }

        if (statusText != null)
        {
            string stateLabel = playerVitals.IsAlive ? "ALIVE" : "DEAD";
            statusText.text = $"{stateLabel}  |  Mana: {playerVitals.CurrentResource:F0} / {playerVitals.MaxResource:F0}";
        }
    }
}
