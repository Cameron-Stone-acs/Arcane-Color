using UnityEngine;
using UnityEngine.InputSystem;

public class CastController : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction Attack_Action;
    [SerializeField] private InputAction selected_Spell_Slot_Action;

    [SerializeField] private Transform Spawn_Location;
    [SerializeField] private Transform camera_Transform;

    private SpellLoudout spell_Loudout_Script;
    MagicManager magic_Manager;
    private UIManager UImanager;

    private GameObject barrage_Object;

    private int Current_Spell = 1;
    [SerializeField] private SpellData[] Saved_Spell_Data;
    private float[] lastCastTimeBySlot;

    float time_since_last_cast = 0;
    float cast_cooldown;

    void Awake()
    {
        UImanager = UIManager.Instance;

        selected_Spell_Slot_Action = actions.FindAction("Switch");
        Attack_Action = actions.FindAction("Attack");

        magic_Manager = GetComponent<MagicManager>();
        spell_Loudout_Script = GetComponent<SpellLoudout>();

        Saved_Spell_Data = new SpellData[7];
        Saved_Spell_Data[0] = Resources.Load<SpellData>("Data/Spells/Player/Spell1");
        Saved_Spell_Data[1] = Resources.Load<SpellData>("Data/Spells/Player/Spell2");
        Saved_Spell_Data[2] = Resources.Load<SpellData>("Data/Spells/Player/Spell3");
        Saved_Spell_Data[3] = Resources.Load<SpellData>("Data/Spells/Player/Spell4");
        Saved_Spell_Data[4] = Resources.Load<SpellData>("Data/Spells/Player/Spell5");
        Saved_Spell_Data[5] = Resources.Load<SpellData>("Data/Spells/Player/Spell6");
        Saved_Spell_Data[6] = Resources.Load<SpellData>("Data/Spells/Player/Spell7");

        lastCastTimeBySlot = new float[Saved_Spell_Data.Length];
    }

    // Update is called once per frame
    void Update()
    {
        if (selected_Spell_Slot_Action.triggered) 
        { 
            Current_Spell = (int)selected_Spell_Slot_Action.ReadValue<float>() - 1;
        }

        if (Attack_Action.WasPerformedThisFrame())
        {
            SpellData Current_Spell_Data = Saved_Spell_Data[Current_Spell];

            cast_cooldown = Current_Spell_Data.cooldown;
            Current_Spell_Data.spell_sender = gameObject.name;
            Color Current_Spell_Color = Current_Spell_Data.color;

            if (magic_Manager.Cast_This_Spell(Current_Spell_Data.mana_Cost))
            {
                if (Current_Spell_Data.Projectile)
                {
                    GameObject projectile_object = Instantiate(Current_Spell_Data.projectile_PreFab, Spawn_Location.position, camera_Transform.rotation);
                    
                    Projectile projectile = projectile_object.GetComponent<Projectile>();
                    projectile_object.GetComponent<MeshRenderer>().material.color = Current_Spell_Color;
                }
                else if (Current_Spell_Data.Barrage)
                {
                    barrage_Object = Instantiate(Current_Spell_Data.projectile_PreFab, Spawn_Location.position, camera_Transform.rotation, Spawn_Location);

                    ParticleSystemRenderer barrage_Object_ParticleSystemRenderer = barrage_Object.GetComponent<ParticleSystemRenderer>();
                    barrage_Object_ParticleSystemRenderer.material.color = Current_Spell_Color;

                    barrage_Object.GetComponent<ParticleSystem>().Play();
                }
            }
        }
        if (Attack_Action.WasReleasedThisFrame() && barrage_Object != null)
        {
            barrage_Object.GetComponent<ParticleSystem>().Stop();
            Destroy(barrage_Object, 2f);
        }
    }
}
