using UnityEngine;

public class Checkpoint : MonoBehaviour
{

    private Vector2 CheckpointPosition;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.UpdateSaves(CheckpointPosition);
        }
    }


    private void Awake()
    {
        CheckpointPosition = transform.position;
    }
}
