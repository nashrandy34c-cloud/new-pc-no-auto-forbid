using System;
using HarmonyLib;
using Verse;
using RimWorld;

namespace NoAutoForbid
{
    [StaticConstructorOnStartup]
    public static class Startup
    {
        internal static int depth;

        static Startup()
        {
            var h = new Harmony("me.noautoforbid");
            var before = new HarmonyMethod(typeof(Startup), nameof(Enter));
            var after = new HarmonyMethod(typeof(Startup), nameof(Exit));

            // While these run (death, downed), nothing can be forbidden
            h.Patch(AccessTools.Method(typeof(Pawn), "Kill"), prefix: before, finalizer: after);
            h.Patch(AccessTools.Method(typeof(Pawn_HealthTracker), "MakeDowned"), prefix: before, finalizer: after);
            h.Patch(AccessTools.Method(typeof(Pawn), "DropAndForbidEverything"), prefix: before, finalizer: after);

            h.Patch(AccessTools.PropertySetter(typeof(CompForbiddable), "Forbidden"),
                prefix: new HarmonyMethod(typeof(Startup), nameof(KeepAllowed)));
        }

        public static void Enter() { depth++; }

        public static void Exit() { depth--; }

        public static void KeepAllowed(ref bool value)
        {
            if (depth > 0) value = false;
        }
    }
}
