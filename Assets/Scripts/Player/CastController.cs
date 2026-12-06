using UnityEngine;
using UnityEngine.InputSystem;

public class CastController : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction Attack_Action;

    [SerializeField] private Transform Spawn_Location;
    [SerializeField] private Transform camera_Transform;

    private SpellLoudout spell_Loudout_Script;
    public GameObject[] Spell_Cast_PreFabs;
    private int Current_Spell = 1;
    [SerializeField] private SpellData[] Saved_Spell_Data;
    MagicManager magic_Manager;

    float time_since_last_cast = 0;
    float cast_cooldown;

    bool barrage_Is_Active = false;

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
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Attack_Action.IsPressed())
        {
            SpellData Current_Spell_Data = Saved_Spell_Data[Current_Spell - 1];
            Current_Spell = spell_Loudout_Script.currentSlot;
            cast_cooldown = Current_Spell_Data.cooldown;
            if (magic_Manager.Cast_This_Spell(Current_Spell_Data.mana_Cost) && (Time.time - time_since_last_cast > cast_cooldown || barrage_Is_Active)) //spells do not get velocity applied to object rotation (don't know why)
            {
                if (spell_Loudout_Script.selected_Cast_PreFab < 4 || spell_Loudout_Script.selected_Cast_PreFab > 3)
                {
                    Debug.Log("running");
                   // magic_Manager.Subtract_Spell_Cost(Current_Spell_Data.mana_Cost);
                    Current_Spell_Data.projectile_PreFab = Spell_Cast_PreFabs[spell_Loudout_Script.selected_Cast_PreFab];
                    Current_Spell_Data.spell_sender = gameObject.name;
                    GameObject Current_Spell_Object = Instantiate(Current_Spell_Data.projectile_PreFab, Spawn_Location.position, camera_Transform.rotation);
                    Current_Spell_Object.GetComponent<Rigidbody>().AddForce(Current_Spell_Data.projectile_Speed * Spell_Cast_PreFabs[spell_Loudout_Script.selected_Cast_PreFab].GetComponent<Projectile>().speed_Modifier * Current_Spell_Object.transform.forward);
                    Current_Spell_Object.transform.localScale = Current_Spell_Data.projectile_Size * Spell_Cast_PreFabs[spell_Loudout_Script.selected_Cast_PreFab].GetComponent<Projectile>().size_Modifier * Vector3.one;
                    time_since_last_cast = Time.time;
                }
                else if (spell_Loudout_Script.selected_Cast_PreFab == 3) // needs to spawn the barrage spell in and keep it locked to the player till the mouse is released
                {

                }
                else if (spell_Loudout_Script.selected_Cast_PreFab > 4) Debug.Log("apply effect/extrude placeholder");
            }
            else Debug.Log("Broke");
        }
    }
}
