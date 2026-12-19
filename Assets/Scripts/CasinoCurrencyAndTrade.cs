using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
public class CasinoCurrencyAndTrade : MonoBehaviour
{
    [Serializable]
    public class TradeItem
    {
        public string itemName;
        public int price;
        public bool purchased;
        public Button purchaseButton;
        public TextMeshProUGUI buttonText;
    }
    [Header("Currency")]
    public int playerCredits = 500;
    public event Action<int> OnCreditsChanged;

    [Header("Trade Menu UI")]
    public GameObject tradingPanel;
    public TextMeshProUGUI tradeCreditsText;
    [Header("Cele 3 piese (Hardcodate)")]
    public TradeItem[] items = new TradeItem[3]
    {
        new TradeItem { itemName = "Piesa 1", price = 100, purchased = false },
        new TradeItem { itemName = "Piesa 2", price = 200, purchased = false },
        new TradeItem { itemName = "Piesa 3", price = 300, purchased = false }
    };
    private void Start()
    {
        if(tradingPanel != null)
            tradingPanel.SetActive(false);
        RefreshTradeUI();
        OnCreditsChanged?.Invoke(playerCredits);
    }
    public bool HasEnoughCredits(int amount)
    {
        return playerCredits >= amount;
    }
    public void AddCredits(int amount)
    {
        if (amount <= 0) return;
        playerCredits += amount;
        OnCreditsChanged?.Invoke(playerCredits);
        RefreshTradeUI();
    }
    public bool SpendCredits(int amount)
    {
        if (amount <= 0 || playerCredits < amount) return false;
        playerCredits -= amount;
        OnCreditsChanged?.Invoke(playerCredits);
        RefreshTradeUI();
        return true;
    }
    public void BuyItem(int index)
    {
        if (index < 0 || index >= items.Length) return;
        TradeItem item = items[index];
        if (item.purchased) return;
        if (!SpendCredits(item.price)) return;

        item.purchased = true;
        RefreshTradeUI();
    }
    public void ToggleTradingPanel()
    {
        if(tradingPanel != null)
            tradingPanel.SetActive(!tradingPanel.activeSelf);
    }
    private void RefreshTradeUI()
    {
        if(tradeCreditsText)
            tradeCreditsText.text = $"Credite: {playerCredits}";
        for(int i=0; i<items.Length; i++)
        {
            TradeItem item = items[i];
            if(item.purchaseButton ==null )continue;
            if(item.purchased)
            {
                item.purchaseButton.interactable = false;
                if(item.buttonText)item.buttonText.text = "Cumpărat";
            }
            else
            {
                item.purchaseButton.interactable = HasEnoughCredits(item.price);
                if(item.buttonText)item.buttonText.text = $"Cumpără ({item.price})";
            }

        }
    }
}
