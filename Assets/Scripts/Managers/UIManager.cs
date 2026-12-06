using System;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private Canvas canvas;
    private GameObject HUD;
    private GameObject Spell_Slots;
    private GameObject[] Spell_Slots_Images;
    [SerializeField] private HealthSystem health_System;
    [SerializeField] private MagicManager magic_Manager;
    [SerializeField] private Sprite[] cast_Object_Images;
    [SerializeField] private Image cast_UI_Image;
    [SerializeField] private Slider health_Slider;
    [SerializeField] private Slider mana_Slider;


    public static UIManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;

        health_System = GameObject.Find("Player Physics Model").GetComponent<HealthSystem>();
        magic_Manager = GameObject.Find("Player Physics Model").GetComponent<MagicManager>();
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

        cast_UI_Image.sprite = cast_Object_Images[0];

        Update_Dynamic_HUD_Elements();
    }

    public void Update_Current_Slot(int currentslot)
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
    
    public void Update_Cast_Object_Image(int selected_Cast_Image)
    {
        cast_UI_Image.sprite = cast_Object_Images[selected_Cast_Image];
    }

    public void Update_Dynamic_HUD_Elements()
    {
        health_Slider.maxValue = health_System.max_Health;
        mana_Slider.maxValue = magic_Manager.max_Mana;
        health_Slider.value = health_System.current_Health;
        mana_Slider.value = magic_Manager.current_Mana;
    }
}
