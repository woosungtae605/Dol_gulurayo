using Menbers.Wst._01.Code.WagonAndStone.Reset;
using Menbers.Wst._01.Code.WagonAndStone.Wagons;
using System;
using UnityEngine;

namespace Menbers.Wst._01.Code.WagonAndStone.Stones
{
    public class HitPlayer : MonoBehaviour, IResetable
    {
        private bool stop;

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
            stop = false;
        }

        private void Update()
        {
            if (stop) return;
            DetectPlayer();
        }

        public void DetectPlayer()
        {
            RaycastHit2D[] hitters = Physics2D.CircleCastAll(transform.position, transform.localScale.x / 2, Vector2.zero);

            foreach (var hitter in hitters)
            {
                if (hitter.transform.TryGetComponent<WagonDie>(out WagonDie wagon))
                {
                    wagon.PlayerDie();
                    stop = true;
                }
            }
        }

        public void ResetState()
        {
            stop = false;
        }
    }

}