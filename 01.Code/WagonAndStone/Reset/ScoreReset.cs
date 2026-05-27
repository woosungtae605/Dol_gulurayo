using Menbers.Wst._01.Code.WagonAndStone.Reset;
using UnityEngine;
using ScoreManager1 = Members.PTY.Scripts.UI.ScoreManager;

public class ScoreReset : MonoBehaviour, IResetable
{
    private void OnEnable()
    {
        ResetManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        ResetManager.Instance.Unregister(this);
    }

    public void ResetState()
    {
        ScoreManager1.Instance.ResetCombo();
        ScoreManager1.Instance.ScoreUp(-ScoreManager1.Instance.CurrentScore);
        ScoreManager1.Instance.ResetPerformance();
    }
}
