using Menbers.Wst._01.Code.WagonAndStone.Reset;
using Menbers.Wst._01.Code.WagonAndStone.Wagons;
using UnityEngine;

public class DistanceChecker : MonoBehaviour, IResetable
{
    private float cumulativeDistance;

    public float Distance => cumulativeDistance;

    private void OnEnable()
    {
        ResetManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        ResetManager.Instance.Unregister(this);
    }

    public void MoveDistance(float speed, float deltaTime)
    {
        cumulativeDistance += speed * deltaTime;
    }

    public void ResetState()
    {
        cumulativeDistance = 0f;
    }
}
