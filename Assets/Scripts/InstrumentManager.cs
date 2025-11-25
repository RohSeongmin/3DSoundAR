using System.Collections.Generic;
using UnityEngine;

public class InstrumentManager : MonoBehaviour
{
    private static List<InstrumentAudioLoader> instruments = new List<InstrumentAudioLoader>();

    public static void Register(InstrumentAudioLoader inst)
    {
        instruments.Add(inst);
    }

    static public void PlayAll()
    {
        foreach (var inst in instruments)
        {
            inst.Play();
        }
    }

    static public void StopAll()
    {
        foreach (var inst in instruments)
        {
            inst.Stop();
        }
    }
    static public void ResetAll()
    {
        foreach (var inst in instruments)
        {
            inst.ResetP();
        }
    }
}