using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "SpellData", menuName = "Scriptable Objects/Spell")]
public class SpellData : ScriptableObject
{
    public string spellName;
    public float cooldown;
    public float damage;
    public float knockback; 
    public float heal;
    public float projectile_Speed;
    public float projectile_Size;
    public float AOE_Effect_Size;
    public float mana_Cost;
    public string[] element_Attributes;
    public Color color;
    public Sprite icon;
    public GameObject projectile_PreFab;
    public string spell_sender;

    public bool is_Hold_Spell;  // Meaning a spell like "barrage" where the player holds down the button to keep casting it
    public bool is_Tap_Spell;  // Meaning a spell like "projectile" where the player taps the button to cast it once
}
