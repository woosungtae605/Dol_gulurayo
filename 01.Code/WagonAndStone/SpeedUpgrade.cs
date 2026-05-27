using System;
using System.Collections;
using System.Net.NetworkInformation;
using UnityEngine;

namespace Menbers.Wst._01.Code.WagonAndStone
{

    public enum UpgradeType { Plus, Multiply}
    public class SpeedUpgrade : MonoBehaviour
    {
        public float currentSpeed { get; private set; }
        [field: SerializeField] public float maxSpeed { get; private set; }
        [SerializeField] private float descreaseSpeed;
        [field: SerializeField]public float baseSpeed { get; private set; }

        private Coroutine _coroutine;

        public event Action<float> OnSpeedChanged;

        private void Start()
        {
            currentSpeed = baseSpeed;
        }
        public void InitializeSpeed(float speedValue)
        {
            currentSpeed = Mathf.Clamp(speedValue, 0f, maxSpeed);
            OnSpeedChanged?.Invoke(currentSpeed);
        }

        public void StopSpeed()
        {
            currentSpeed = 0;
            OnSpeedChanged?.Invoke(currentSpeed);
        }
        public void UpgradeSpeed(UpgradeType upgradeType, float upgradeValue)
        {
            switch (upgradeType)
            {
                case UpgradeType.Plus:
                    currentSpeed += upgradeValue;
                    break;

                case UpgradeType.Multiply:
                    currentSpeed *= upgradeValue;
                    break;
            }
            currentSpeed = Mathf.Clamp(currentSpeed, 0f, maxSpeed);
            OnSpeedChanged?.Invoke(currentSpeed);

            if (_coroutine != null)
                StopCoroutine(_coroutine);

            _coroutine = StartCoroutine(DecreaseSpeed());
        }

        private IEnumerator DecreaseSpeed()
        {
            while (currentSpeed > baseSpeed)
            {
                yield return new WaitForSeconds(1f);
                currentSpeed = Mathf.Max(currentSpeed - descreaseSpeed, baseSpeed);
                OnSpeedChanged?.Invoke(currentSpeed);
            }
        }
    }
}
