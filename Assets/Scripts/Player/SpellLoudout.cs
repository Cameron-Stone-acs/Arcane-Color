using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class SpellLoudout : MonoBehaviour
{
    // Input
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction selected_Spell_Slot_Action;
    [SerializeField] private InputAction selected_Spell_Cast_Action;
    public int currentSlot = 1;
    public int selected_Cast_PreFab = 0;

    private UIManager UImanager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selected_Spell_Slot_Action = actions.FindAction("Switch");
        selected_Spell_Cast_Action = actions.FindAction("Scroll");
        UImanager = UIManager.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        selected_Cast_PreFab = (int)Mathf.Repeat(selected_Cast_PreFab - (int) selected_Spell_Cast_Action.ReadValue<float>(), 6);
        if (selected_Spell_Cast_Action.triggered) UImanager.Update_Cast_Object_Image(selected_Cast_PreFab);

        if (selected_Spell_Slot_Action.triggered) 
        { 
            currentSlot = (int)actions.FindAction("Switch").ReadValue<float>();    
            UImanager.Update_Current_Slot(currentSlot);
        }
    }

    // Put the equipped spells in a loudout
    [SerializeField] private SpellData[] slots = new SpellData[7];
    public SpellData GetSpell(int slotNumber)
    {
        int index = slotNumber - 1;

        if (index < 0 || index >= slots.Length) return null;

        return slots[index];
    }
}
