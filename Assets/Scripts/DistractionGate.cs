using UnityEngine;

// Shared by the TV and the vacuum: only one distraction can run at a time, and there must be a
// break of at least MinBreak seconds between one ending and the next one starting.
// None of them switches on in the hazard night (round 2) or after a round has ended.
public static class DistractionGate
{
    public static float MinBreak = 10f;

    static bool active;
    static float lastEnd = -999f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        active = false;
        lastEnd = -999f;
    }

    // round in which the appliances never switch on (the hazard night)
    public static int OffInRound = 2;

    // the appliances stay quiet in the hazard night and once a round is over
    public static bool Disabled
    {
        get
        {
            if (RoundManager.CurrentRound == OffInRound) return true;
            return RoundManager.Instance != null && RoundManager.Instance.RoundOver;
        }
    }

    public static bool CanStart()
    {
        return !active && Time.time - lastEnd >= MinBreak;
    }

    public static void Started() { active = true; }

    public static void Ended()
    {
        active = false;
        lastEnd = Time.time;
    }
}
