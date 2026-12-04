using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 100f;

    void Awake()
    {
        GetComponent<Rigidbody>().AddForce(transform.up * speed);
    }
}
