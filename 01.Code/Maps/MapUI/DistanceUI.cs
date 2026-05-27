using TMPro;
using UnityEngine;

public class DistanceUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI proUGUI;

    public void DistanceCheck(float firstDistance)
    {
        proUGUI.text = $"{firstDistance:f0}m";
    }
}
