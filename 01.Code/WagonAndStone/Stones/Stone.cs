using Menbers.Wst._01.Code.WagonAndStone.GameStart;
using Menbers.Wst._01.Code.WagonAndStone.Reset;
using System;
using System.Collections;
using UnityEngine;
using UnityUtilities.Mathmatics;
using ScoreManager1 = Members.PTY.Scripts.UI.ScoreManager;

namespace Menbers.Wst._01.Code.WagonAndStone.Stones
{
    public class Stone : MonoBehaviour, IResetable, IStartable
    {
        public SpeedUpgrade stoneSpeed { get; private set; }
        public DistanceChecker distanceChecker { get; private set; }
        public StoneRotate stoneRotate { get; private set; }

        [Header("Setting value")]
        [SerializeField] private float midTime;
        [SerializeField] private float upgradeSpeed;
        [Range(0.0001f, 100000f)]
        [SerializeField] private float steepness;
        [SerializeField] private SoundDataSO dataSO;

        private float time;

        private Vector3 firstPosition;

        private bool isStart = false;

        private bool canSound;

        private void Awake()
        {
            stoneSpeed = GetComponent<SpeedUpgrade>();
            distanceChecker = GetComponent<DistanceChecker>();
            stoneRotate = GetComponent<StoneRotate>();
        }

        private void OnEnable()
        {
            ResetManager.Instance.Register(this);
            StartManager.Instance.Register(this);
        }

        private void OnDisable()
        {
            ResetManager.Instance.Unregister(this);
            StartManager.Instance.Unregister(this);
        }

        private void Start()
        {
            firstPosition = transform.position;
        }

        private void Update()
        {
            stoneRotate.RotateBySpeed(stoneSpeed.currentSpeed);
            if (!isStart) return;

            distanceChecker.MoveDistance(stoneSpeed.currentSpeed, Time.deltaTime);

            if(ScoreManager1.Instance.Performance <= 0)
            {
                isStart = false;
                StoneKillPlayer();
            }
            else
            {
                time += Time.deltaTime;
                StoneSpeedUp();
            }

            if(!canSound)
            {
                StartCoroutine(SoundGo());
            }
        }

        public void StoneKillPlayer()
        {
            if(IsInCameraView(transform.position+ new Vector3(transform.localScale.x,0,0)))
            {
                stoneSpeed.InitializeSpeed(20);
            }
            else
            {
                transform.position = new Vector3(firstPosition.x - 4, firstPosition.y + 1.1f, transform.position.z);
                stoneSpeed.InitializeSpeed(20);
            }
        }
        private bool IsInCameraView(Vector3 worldPos)
        {
            Camera cam = Camera.main;
            if (cam == null) return false;

            Vector3 viewportPos = cam.WorldToViewportPoint(worldPos);

            return viewportPos.z > 0 &&
                   viewportPos.x >= 0f && viewportPos.x <= 1f &&
                   viewportPos.y >= 0f && viewportPos.y <= 1f;
        }

        public void StoneSpeedUp()
        {
            float s = Algebra.Sigmoid(-(time - midTime)* steepness);
            float speed = stoneSpeed.baseSpeed + s * upgradeSpeed;
            stoneSpeed.InitializeSpeed(speed);
        }

        public void ResetState()
        {
            stoneSpeed.InitializeSpeed(stoneSpeed.baseSpeed);
            transform.position = firstPosition;
            time = 0;
            isStart = true;
        }

        public void GoStart()
        {
            isStart = true;
        }

        public void DontStart()
        {
            isStart = false;
        }

        IEnumerator SoundGo()
        {
            canSound = true;
            SoundManager.Instance.PlaySound(dataSO);
            yield return new WaitForSeconds(5f);
            canSound = false;
        }
    }
}
