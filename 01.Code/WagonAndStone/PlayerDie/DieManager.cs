using Menbers.Wst._01.Code.WagonAndStone.PlayerDie;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityUtilities;

public class DieManager : MonoSingleton<DieManager>
{
    private readonly HashSet<IDieEventable> dieables = new();

    public void Register(IDieEventable resetable)
    {
        dieables.Add(resetable);
    }

    public void Unregister(IDieEventable resetable)
    {
        dieables.Remove(resetable);
    }

    public void DieAll()
    {
        foreach (var dieable in dieables.ToArray())
        {
            dieable.DieEvent();
        }
    }
}
