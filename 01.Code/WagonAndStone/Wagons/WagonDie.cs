using DG.Tweening;
using Menbers.Wst._01.Code.WagonAndStone.Reset;
using System;
using UnityEngine;
using UnityEngine.Events;


namespace Menbers.Wst._01.Code.WagonAndStone.Wagons
{
    public class WagonDie : MonoBehaviour, IResetable
    {
        private Collider2D _collider;

        public bool isDie { get; private set; }

        public event Action<float> OnDie;
        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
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
            isDie = false;
        }

        public void PlayerDie()
        {
            _collider.isTrigger = true;
            isDie = true;

            OnDie?.Invoke(0);
            Debug.Log("Á×À½ ½ÇÇà");
            DieManager.Instance.DieAll();
        }

        public void ResetState()
        {
            isDie = false;
            _collider.isTrigger = false;
        }
    }

}