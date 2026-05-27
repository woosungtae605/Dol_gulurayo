using Menbers.Wst._01.Code.WagonAndStone;
using Menbers.Wst._01.Code.WagonAndStone.GameStart;
using Menbers.Wst._01.Code.WagonAndStone.Reset;
using System.Collections;
using UnityEngine;
using ScoreManager1 = Members.PTY.Scripts.UI.ScoreManager;
namespace Menbers.Wst._01.Code.WagonAndStone.Wagons
{
    public class Wagon : MonoBehaviour, IResetable, IStartable
    {
        public SpeedUpgrade wagonSpeed { get; private set; }
        public DistanceChecker distanceChecker { get; private set; }
        public WagonDie wagonDie { get; private set; }

        [SerializeField] private SoundDataSO dataSO;

        private bool canSound;

        private bool soundgogo;

        private Vector3 firstPosition;

        private void Awake()
        {
            wagonSpeed = GetComponent<SpeedUpgrade>();
            distanceChecker = GetComponent<DistanceChecker>();
            wagonDie = GetComponent<WagonDie>();
        }
        private void OnEnable()
        {
            wagonDie.OnDie += wagonSpeed.InitializeSpeed;
            ResetManager.Instance.Register(this);
            StartManager.Instance.Register(this);
        }

        private void OnDisable()
        {
            wagonDie.OnDie -= wagonSpeed.InitializeSpeed;
            ResetManager.Instance.Unregister(this);
            StartManager.Instance.Unregister(this);
        }

        private void Start()
        {
            firstPosition = transform.position;
            wagonSpeed.InitializeSpeed(wagonSpeed.baseSpeed);
        }

        private void Update()
        {
            if (wagonDie.isDie) return;
            distanceChecker.MoveDistance(wagonSpeed.currentSpeed, Time.deltaTime);

            if(ScoreManager1.Instance.Performance <= 0)
            {
                wagonSpeed.InitializeSpeed(wagonSpeed.baseSpeed);
            }
            if (wagonSpeed.currentSpeed > 0.5f && soundgogo)
            {
                if (!canSound)
                {
                    SoundManager.Instance.PlaySound(dataSO);
                    StartCoroutine(SoundGO());
                }
            }
        }

        public void ResetState()
        {
            wagonSpeed.InitializeSpeed(wagonSpeed.baseSpeed);
            transform.position = firstPosition;
        }

        IEnumerator SoundGO()
        {
            canSound = true;
            yield return new WaitForSeconds(10);
            canSound = false;
        }

        public void GoStart()
        {
            soundgogo = true;
        }

        public void DontStart()
        {
            soundgogo = false;
        }
    }

}