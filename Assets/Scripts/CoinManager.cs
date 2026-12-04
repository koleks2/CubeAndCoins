using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private GameObject Door;

    private int coins = 0;

    public void AddCoin()
    {
        coins++;
        coinText.text = "Coins: " + coins;
        
        if(coins >= 5)
        {
            Door.SetActive(false);
        }
    }
}
