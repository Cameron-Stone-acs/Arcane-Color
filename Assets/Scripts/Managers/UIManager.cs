using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private Canvas canvas;
    private GameObject HUD;
    private GameObject SpellSlots;
    private GameObject[] SpellSlotsImages;

    public static UIManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;

        canvas = FindFirstObjectByType<Canvas>();
        HUD = canvas.transform.Find("HUD").gameObject;
        SpellSlots = HUD.transform.Find("Spell Slots").gameObject;

        SpellSlotsImages = new GameObject[7];
        SpellSlotsImages[0] = SpellSlots.transform.Find("Slot1").gameObject;
        SpellSlotsImages[1] = SpellSlots.transform.Find("Slot2").gameObject;
        SpellSlotsImages[2] = SpellSlots.transform.Find("Slot3").gameObject;
        SpellSlotsImages[3] = SpellSlots.transform.Find("Slot4").gameObject;
        SpellSlotsImages[4] = SpellSlots.transform.Find("Slot5").gameObject;
        SpellSlotsImages[5] = SpellSlots.transform.Find("Slot6").gameObject;
        SpellSlotsImages[6] = SpellSlots.transform.Find("Slot7").gameObject;
    }

    public void UpdateCurrentSlot(int currentslot)
    {
        for (int i = 0; i < SpellSlotsImages.Length; i++)
        {
            if (i == currentslot - 1)
            {
                SpellSlotsImages[i].GetComponent<Image>().color = Color.yellow;
            }
            else
            {
                SpellSlotsImages[i].GetComponent<Image>().color = Color.white;
            }
        }
    }
}
