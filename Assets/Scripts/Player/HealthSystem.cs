using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] public const float default_Max_Health = 100;
    [SerializeField] public const float default_Health_Regen = 1;
    [SerializeField] public const float default_Health_Regen_Delay = 2;

    [Header("Settings changed by other scripts")]
    [SerializeField] public float max_Health;
    [SerializeField] public float health_Regen;
    [SerializeField] public float health_Regen_Delay;

    [Header("Global")]
    [SerializeField] public float tick_Rate = 0.5f; // how long before one tick occurs in seconds

    public float current_Health;
    private float time_Since_Damage_Taken = 0f;
    private float time_Since_Regen = 0f;

    private DeathManager death_Manager;
    private UIManager UI_Manager;
    void Awake()
    {
        UI_Manager = UIManager.Instance;
        death_Manager = GetComponent<DeathManager>();
        current_Health = default_Max_Health;
        max_Health = default_Max_Health;
        health_Regen = default_Health_Regen;
        health_Regen_Delay = default_Health_Regen_Delay;
    }

    void Update() // handles health regen and nothing else
    {
        if (Time.time - time_Since_Damage_Taken > health_Regen_Delay && current_Health < max_Health && Time.time - time_Since_Regen > tick_Rate)
        {
            current_Health += health_Regen;
            UI_Manager.Update_Dynamic_HUD_Elements();
            time_Since_Regen = Time.time;
        }
    }

    public void Deal_Damage (float damage_Amount) // Called by other functions when damage is delt
    {
        UI_Manager.Update_Dynamic_HUD_Elements();
        time_Since_Damage_Taken = Time.time;
        current_Health -= damage_Amount;
        if (max_Health <= 0) death_Manager.Death(); // call death script
    }

    public void Heal (float heal_Amount) // Called by other functions when healing is applied
    {
        UI_Manager.Update_Dynamic_HUD_Elements();
        current_Health += heal_Amount;
        if (current_Health > max_Health) current_Health = max_Health;
    }

    public void Modify_Health_System(string variable_To_Change, float changed_Value) // Used to change a modifiable value i.e: Modify_Health_System(max_Health, 200)
    {
        if (variable_To_Change == "max_Health")
        {
            max_Health = changed_Value;
            UI_Manager.Update_Dynamic_HUD_Elements();
        }
        else if (variable_To_Change == "health_Regen") health_Regen = changed_Value;
        else if (variable_To_Change == "health_Regen_Delay") health_Regen_Delay = changed_Value;
        else Debug.Log("ERROR: variable_To_Change is invalid");
    }
}
