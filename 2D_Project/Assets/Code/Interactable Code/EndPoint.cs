using UnityEngine;

public class EndPoint : MonoBehaviour
{
    public string LeveltoLoad;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.LoadLevel(LeveltoLoad);
            GameManager.Instance.ResetRespawn();
        }
    }
}
