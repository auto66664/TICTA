using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ปุ่ม coin: กดทุกครั้ง -> เพิ่มจำนวนแล้วอัปเดตที่ coin_amount
public class CoinClicker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button coinButton;         // ปุ่ม coin ที่กด
    [SerializeField] private TMP_Text coinAmountText;   // ลาก coin_amount มาใส่

    [Header("Options")]
    [SerializeField] private int amountPerClick = 1;    // เพิ่มทีละเท่าไหร่ต่อคลิก
    [SerializeField] private bool saveProgress = true;  // จำจำนวน coin ไว้หลังปิดเกม

    private const string SaveKey = "coinAmount";
    private int coinAmount = 0;

    private void Awake()
    {
        // โหลดค่าที่เคยเซฟ (ถ้าเปิดใช้)
        if (saveProgress)
            coinAmount = PlayerPrefs.GetInt(SaveKey, 0);

        UpdateDisplay();

        if (coinButton != null)
            coinButton.onClick.AddListener(OnCoinClicked);
    }

    public void OnCoinClicked()
    {
        coinAmount += amountPerClick;
        UpdateDisplay();

        if (saveProgress)
        {
            PlayerPrefs.SetInt(SaveKey, coinAmount);
            PlayerPrefs.Save();
        }
    }

    private void UpdateDisplay()
    {
        if (coinAmountText != null)
            coinAmountText.text = coinAmount.ToString();
    }
}
