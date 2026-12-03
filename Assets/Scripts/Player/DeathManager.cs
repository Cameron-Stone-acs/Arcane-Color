using UnityEngine;

public class DeathManager : MonoBehaviour
{
    public void Death()
    {
        if (gameObject.CompareTag("Player")) return; // Impliment thing that happens when the player dies
        else Destroy(gameObject);
    }
}
