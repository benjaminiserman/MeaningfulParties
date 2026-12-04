using HarmonyLib;
using MeaningfulParties.PartyCauses;
using RimWorld;

namespace MeaningfulParties.Patches
{
    [HarmonyPatch(typeof(CompDevourer), nameof(CompDevourer.DigestJobFinished))]
    public class CompDevourer_DigestJobFinished
    {
        public static void Prefix(CompDevourer __instance, int ___ticksDigesting, int ___ticksToDigestFully)
        {
            var digestingPawn = __instance.DigestingPawn;
            if (___ticksDigesting >= ___ticksToDigestFully && digestingPawn?.IsColonist == true)
            {
                PartyCauseDefOf.DevourerDigest.Push(digestingPawn);
            }
        }
    }
}