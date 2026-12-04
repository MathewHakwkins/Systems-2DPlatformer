using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{

    [Range(1, 4)]
    [Tooltip("Player Health")]
    public int Health = 1;

    [Range(0.1f, 300f)]
    [Tooltip("Jump Strength")]
    public float JumpStrength = 20;

    [Range(1f, 200f)]
    [Tooltip("Speed")]
    public float Speed = 20;



}
