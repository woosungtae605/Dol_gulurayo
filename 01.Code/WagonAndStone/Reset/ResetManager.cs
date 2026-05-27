using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityUtilities;

namespace Menbers.Wst._01.Code.WagonAndStone.Reset
{
    public class ResetManager : MonoSingleton<ResetManager>
    {
        private readonly HashSet<IResetable> resetables = new();

        public void Register(IResetable resetable)
        {
            resetables.Add(resetable);
        }

        public void Unregister(IResetable resetable)
        {
            resetables.Remove(resetable);
        }

        public void ResetAll()
        {
            foreach (var resetable in resetables.ToArray())
            {
                resetable.ResetState();
            }
        }
    }

}

