using UnityEngine;

public class MagicManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] public const float default_Max_Mana = 100;
    [SerializeField] public const float default_Mana_Regen = 1;
    [SerializeField] public const float default_Mana_Regen_Delay = 2;

    [Header("Settings changed stuff happening in this script")]
    [SerializeField] public float max_Mana;
    [SerializeField] public float mana_Regen;
    [SerializeField] public float mana_Regen_Delay;

    [Header("Global")]
    [SerializeField] public float tick_Rate = 0.5f; // how long before one tick occurs in seconds

    float current_Mana;

    void Awake()
    {
        current_Mana = default_Max_Mana;
        max_Mana = default_Max_Mana;
        mana_Regen = default_Mana_Regen;
        mana_Regen_Delay = default_Mana_Regen_Delay;
    }
    void Update()
    {

    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Spell"))
        {

        }
    }

    public void Do_Magic_Stuff(SpellData spell_Data)
    {
        current_Mana -= spell_Data.mana_Cost;
    }

    public bool Can_Cast_This_Spell(SpellData spellData)
    {
        if (current_Mana - spellData.mana_Cost < 0) return false;
        return true;
    }
}
