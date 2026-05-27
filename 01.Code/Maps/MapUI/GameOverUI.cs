using DG.Tweening;
using Menbers.Wst._01.Code.Maps.MapUI;
using Menbers.Wst._01.Code.WagonAndStone.GameStart;
using Menbers.Wst._01.Code.WagonAndStone.Reset;
using UnityEngine;

public class GameOverUI : MonoBehaviour, IResetable
{
    [SerializeField] private float move;
    [SerializeField] private float moveTime;
    [SerializeField] private StartUI mainPanel;
    private RectTransform rectTransform;

    private Vector2 firstAnchoredPos;

    private Tweener _dotween;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        ResetManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        ResetManager.Instance.Unregister(this);
    }

    private void Start()
    {
        firstAnchoredPos = rectTransform.anchoredPosition;
    }
    public void PanelMove(float _) // 매개변수 안쓸거임
    {
        _dotween?.Kill();
        _dotween = rectTransform.DOAnchorPosY(move, moveTime);
    }

    public void RestartBTNClick()
    {
        _dotween?.Kill();
        ResetManager.Instance.ResetAll();
    }

    public void MainBTNClick()
    {
        _dotween?.Kill();
        ResetManager.Instance.ResetAll();
        StartManager.Instance.DontStartAll();
        mainPanel.gameObject.SetActive(true);
        mainPanel.SetAllActive(false);
    }

    public void ResetState()
    {
        _dotween?.Kill();
        _dotween = null;
        rectTransform.anchoredPosition = firstAnchoredPos;
    }
}
