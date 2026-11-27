using TMPro;
using UnityEngine;

public class UISCoreCode : MonoBehaviour
{
    public TextMeshProUGUI UIText;

    public void UpdateScore()
    {
        UIText.text = GameManager.Instance.Score.ToString();
    }

}
