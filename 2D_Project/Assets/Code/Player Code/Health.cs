using UnityEngine;

public class Health : MonoBehaviour
{
    public PlayerStats PlayerStats;

    private void Start()
    {
        if (GameManager.Instance.Player != null)
        {
            PlayerStats = GameManager.Instance.Player;
        }
    }
}
