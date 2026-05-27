using TMPro;
using UnityEngine;

public class PlayerSpeedUI : MonoBehaviour
{
    private TextMeshProUGUI proUGUI;
    private void Awake()
    {
        proUGUI = GetComponent<TextMeshProUGUI>();
    }

    public void SpeedUI(float speed)
    {
        proUGUI.text = $"플레이어 속도{speed:f1}";
    }
}
