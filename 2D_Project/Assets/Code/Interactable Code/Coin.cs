using UnityEngine;

public class Coin : MonoBehaviour
{
    public int Value = 0;
    public GameObject UI;
    private UISCoreCode UpdateThis;

    private void Start()
    {
        UpdateThis = UI.GetComponent<UISCoreCode>();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.UpdateScore(Value);
            UpdateThis.UpdateScore();
            Destroy(gameObject);
        }
    }


}
