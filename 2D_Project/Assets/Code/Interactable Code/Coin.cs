using UnityEngine;

public class Coin : MonoBehaviour
{
    public int Value = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.UpdateScore(Value);

            UISCoreCode UpdateThis = collision.transform.GetComponent<UISCoreCode>();
            if (UpdateThis != null)
            {
                UpdateThis.UpdateScore();
            }

            Destroy(gameObject);
        }
    }


}
