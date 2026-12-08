using UnityEngine;
using UnityEngine.InputSystem;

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

    // Put the equipped spells in a loudout
    [SerializeField] private SpellData[] slots = new SpellData[7];
}
