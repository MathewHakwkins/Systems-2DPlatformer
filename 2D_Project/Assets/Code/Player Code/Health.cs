using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
public class Health : MonoBehaviour
{
    public PlayerStats PlayerStats;

    private int HealthNumber;
    public Rigidbody2D rb;
    public CapsuleCollider2D collider;
    private Vector2 moveInput;

    private void Start()
    {
        if (GameManager.Instance.Player != null)
        {
            PlayerStats = GameManager.Instance.Player;
            HealthNumber = PlayerStats.Health;
        }
        else
        {
            return;
        }
    }

    private void OnJump()
    {
        rb.linearVelocityY = PlayerStats.JumpStrength/2;
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void DamageHealth(int Damage)
    {
        HealthNumber -= Damage;
        if (HealthNumber <= 0)
        {
            Respawn();
        }
    }
    public void Respawn()
    {
        transform.position = GameManager.Instance.SavePoint;
        HealthNumber = PlayerStats.Health;  
    }
}
