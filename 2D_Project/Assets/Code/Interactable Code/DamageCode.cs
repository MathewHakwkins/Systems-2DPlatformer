using Unity.VisualScripting;
using UnityEngine;

public class DamageCode : MonoBehaviour
{

    public int Damage;
    private Health PlayerHealth;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Health>() != null)
        {
            PlayerHealth = collision.GetComponent<Health>();
            PlayerHealth.DamageHealth(Damage);
        }
    }


}
