using UnityEngine;
using UnityEngine.InputSystem;

public class SpellLoudout : MonoBehaviour
{
    // Input
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private InputAction Selected_Spell_Slot_Action;
    public int currentSlot = 1;

    private UIManager UImanager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Selected_Spell_Slot_Action = actions.FindAction("Switch");
        UImanager = UIManager.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        if (Selected_Spell_Slot_Action.triggered) 
        { 
            currentSlot = (int)actions.FindAction("Switch").ReadValue<float>(); 
            UImanager.UpdateCurrentSlot(currentSlot);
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
