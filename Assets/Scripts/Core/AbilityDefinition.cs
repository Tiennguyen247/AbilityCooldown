using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Ability Prototype/Ability Definition")]
public class AbilityDefinition : ScriptableObject
{
    [Header("Identity")]
    public string abilityName = "New Ability";
    public Sprite icon;

    [Header("Rules")]
    [Min(0.1f)] public float cooldownDuration = 3f;
    [Min(0f)] public float resourceCost = 20f;

    [Header("Input")]
    public KeyCode activationKey = KeyCode.Alpha1;
}
