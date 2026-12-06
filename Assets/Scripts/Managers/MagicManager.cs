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

    private UIManager UI_Manager;

    public float current_Mana;

    void Awake()
    {
        UI_Manager = UIManager.Instance;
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
            UI_Manager.Update_Dynamic_HUD_Elements();
            Debug.Log("Hit");
        }
    }
    private void OnParticleCollision(GameObject collision)
    {
        if (collision.CompareTag("Spell"))
        {
            UI_Manager.Update_Dynamic_HUD_Elements();
        }
    }

    public void Subtract_Spell_Cost(float mana_Cost)
    {
        current_Mana -= mana_Cost;
        UI_Manager.Update_Dynamic_HUD_Elements();
    }
    public bool Cast_This_Spell(float mana_Cost)
    {
        if (current_Mana - mana_Cost < 0) return false;
        return true;
    }
}
