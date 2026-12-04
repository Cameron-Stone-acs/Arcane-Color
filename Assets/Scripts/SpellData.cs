using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "SpellData", menuName = "Scriptable Objects/Spell")]
public class SpellData : ScriptableObject
{
    public string spellName;
    public float cooldown;
    public float damage;
    public float knockback;
    public float heal;
    public float mana_Cost;
    public string[] element_Attributes;
    public Color color;
    public Sprite icon;
    public GameObject projectilePrefab;
}
