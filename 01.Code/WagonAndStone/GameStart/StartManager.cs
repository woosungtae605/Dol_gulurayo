using Menbers.Wst._01.Code.WagonAndStone.Reset;
using System.Collections.Generic;
using UnityEngine;
using UnityUtilities;

namespace Menbers.Wst._01.Code.WagonAndStone.GameStart
{
    public class StartManager : MonoSingleton<StartManager>
    {
        private readonly HashSet<IStartable> startables = new();

        public void Register(IStartable resetable)
        {
            startables.Add(resetable);
        }

        public void Unregister(IStartable resetable)
        {
            startables.Remove(resetable);
        }

        public void StartAll()
        {
            foreach (var resetable in startables)
            {
                resetable.GoStart();
            }
        }

        public void DontStartAll()
        {
            foreach (var resetable in startables)
            {
                resetable.DontStart();
            }
        }
    }

}