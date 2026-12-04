using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private Canvas canvas;
    private GameObject HUD;
    private GameObject Spell_Slots;
    private GameObject[] Spell_Slots_Images;
    private HealthSystem health_System;
    private MagicManager magic_Manager;

    public static UIManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;
        health_System = GetComponent<HealthSystem>();
        magic_Manager = GetComponent<MagicManager>();
        canvas = FindFirstObjectByType<Canvas>();
        HUD = canvas.transform.Find("HUD").gameObject;
        Spell_Slots = HUD.transform.Find("Spell Slots").gameObject;

        Spell_Slots_Images = new GameObject[7];
        Spell_Slots_Images[0] = Spell_Slots.transform.Find("Slot1").gameObject;
        Spell_Slots_Images[1] = Spell_Slots.transform.Find("Slot2").gameObject;
        Spell_Slots_Images[2] = Spell_Slots.transform.Find("Slot3").gameObject;
        Spell_Slots_Images[3] = Spell_Slots.transform.Find("Slot4").gameObject;
        Spell_Slots_Images[4] = Spell_Slots.transform.Find("Slot5").gameObject;
        Spell_Slots_Images[5] = Spell_Slots.transform.Find("Slot6").gameObject;
        Spell_Slots_Images[6] = Spell_Slots.transform.Find("Slot7").gameObject;
    }

    public void UpdateCurrentSlot(int currentslot)
    {
        for (int i = 0; i < Spell_Slots_Images.Length; i++)
        {
            if (i == currentslot - 1)
            {
                Spell_Slots_Images[i].GetComponent<Image>().color = Color.yellow;
            }
            else
            {
                Spell_Slots_Images[i].GetComponent<Image>().color = Color.white;
            }
        }
    }
}
