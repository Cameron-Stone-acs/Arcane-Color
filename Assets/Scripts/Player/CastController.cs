using UnityEngine;
using UnityEngine.InputSystem;

public class CastController : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction Attack_Action;

    [SerializeField] private Transform Spawn_Location;
    [SerializeField] private Transform camera_Transform;

    private SpellLoudout spell_Loudout_Script;
    MagicManager magic_Manager;

    public GameObject[] Spell_Cast_PreFabs;
    private GameObject barrage_Object;

    private int Current_Spell = 1;
    [SerializeField] private SpellData[] Saved_Spell_Data;
    private float[] lastCastTimeBySlot;

    float time_since_last_cast = 0;
    float cast_cooldown;

    void Awake()
    {
        magic_Manager = GetComponent<MagicManager>();
        spell_Loudout_Script = GetComponent<SpellLoudout>();
        Attack_Action = actions.FindAction("Attack");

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
        bool is_Attack_Action_Pressed = false;
        if (Attack_Action.WasPerformedThisFrame()) is_Attack_Action_Pressed = true;
        else if (Attack_Action.WasReleasedThisFrame()) is_Attack_Action_Pressed = false;

        if (Attack_Action.WasReleasedThisFrame() && barrage_Object != null)
        {
            barrage_Object.GetComponent<ParticleSystem>().Stop();
            Destroy(barrage_Object, 2f);
        }

        if (is_Attack_Action_Pressed)
        {
            Current_Spell = spell_Loudout_Script.currentSlot;
            SpellData Current_Spell_Data = Saved_Spell_Data[Current_Spell - 1];

            cast_cooldown = Current_Spell_Data.cooldown;
            Current_Spell_Data.spell_sender = gameObject.name;
            Color Current_Spell_Color = Current_Spell_Data.color;
            int projectile_prefab_index = spell_Loudout_Script.selected_Cast_PreFab;

            if (magic_Manager.Cast_This_Spell(Current_Spell_Data.mana_Cost) && !(Time.time - time_since_last_cast <= cast_cooldown))
            {
                if (Current_Spell_Data.is_Tap_Spell)
                {
                    Debug.Log("running tap spell");

                    GameObject projectile_prefab = Spell_Cast_PreFabs[projectile_prefab_index];
                    Projectile projectile = projectile_prefab.GetComponent<Projectile>();

                    GameObject projectile_object = Instantiate(projectile_prefab, Spawn_Location.position, camera_Transform.rotation);
                    projectile_object.GetComponent<Rigidbody>().AddForce(Current_Spell_Data.projectile_Speed * projectile.speed_Modifier * projectile_object.transform.forward);
                    projectile_object.transform.localScale = Current_Spell_Data.projectile_Size * projectile.size_Modifier * Vector3.one;

                    projectile_object.GetComponent<SpriteRenderer>().material.color = Current_Spell_Color;

                    time_since_last_cast = Time.time;
                }
                else if (Current_Spell_Data.is_Hold_Spell)
                {
                    barrage_Object = Instantiate(Current_Spell_Data.projectile_PreFab, Spawn_Location.position, camera_Transform.rotation, Spawn_Location);

                    ParticleSystem barrage_Object_ParticleSystem = barrage_Object.GetComponent<ParticleSystem>();
                    var main = barrage_Object_ParticleSystem.main;
                    main.startColor = Current_Spell_Color;

                    barrage_Object_ParticleSystem.Play();
                }
            }
        }
    }
}
