using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    [SerializeField] private Text bestScoreText;
    [SerializeField] private int CoinValue;
    private int BestCoin;
    private void Start()
    {
        BestCoin = PlayerPrefs.GetInt("BestCoins", 0);
        bestScoreText.text = "Best Score: " +BestCoin.ToString();
    }
    public void UpdateScoreText()
    {
        CoinValue++;
        scoreText.text = "Coin: "+CoinValue.ToString();
        if (CoinValue > BestCoin)
        {
            BestCoin = CoinValue;
            PlayerPrefs.SetInt("BestCoins", BestCoin);
            PlayerPrefs.Save();
        }
    }
    private void OnEnable()
    {
        PlayerInteractive.CollectCoin += PlayerInteraction_OnCoinCollected;
    }
    private void PlayerInteraction_OnCoinCollected()
    {
        UpdateScoreText();
    }
    private void OnDisable()
    {
        PlayerInteractive.CollectCoin -= PlayerInteraction_OnCoinCollected;
    }
}
