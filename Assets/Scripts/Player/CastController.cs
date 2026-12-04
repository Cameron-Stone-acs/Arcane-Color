using UnityEngine;
using UnityEngine.InputSystem;

public class CastController : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction Attack_Action;

    [SerializeField] private Transform Spawn_Location;

    private SpellLoudout Spell_Loudout_Script;

    private int Current_Spell;
    [SerializeField] private SpellData[] Saved_Spell_Data;

    void Awake()
    {
        Spell_Loudout_Script = gameObject.GetComponent<SpellLoudout>();
        Attack_Action = actions.FindAction("Attack");

        Saved_Spell_Data = new SpellData[7];
        Saved_Spell_Data[0] = Resources.Load<SpellData>("Data/Spells/Spell1");
        Saved_Spell_Data[1] = Resources.Load<SpellData>("Data/Spells/Spell2");
        Saved_Spell_Data[2] = Resources.Load<SpellData>("Data/Spells/Spell3");
        Saved_Spell_Data[3] = Resources.Load<SpellData>("Data/Spells/Spell4");
        Saved_Spell_Data[4] = Resources.Load<SpellData>("Data/Spells/Spell5");
        Saved_Spell_Data[5] = Resources.Load<SpellData>("Data/Spells/Spell6");
        Saved_Spell_Data[6] = Resources.Load<SpellData>("Data/Spells/Spell7");
    }

    // Update is called once per frame
    void Update()
    {
        if (Attack_Action.triggered)
        {
            Current_Spell = Spell_Loudout_Script.currentSlot;
            SpellData Current_Spell_Data = Saved_Spell_Data[Current_Spell];

            GameObject Current_Spell_Object = Instantiate(Current_Spell_Data.projectilePrefab, Spawn_Location.position, Spawn_Location.rotation);
        }
    }
}
