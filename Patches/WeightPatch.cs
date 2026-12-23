using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.Reflection.Utils;
using UnityEngine;

namespace WeightLevelingRedux.Patches
{
    internal class WeightPatch : ModulePatch
    {
        private static bool _cacheValid;
        private static int _cachedExperience;
        private static float _cachedMultiplier = 1f;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.PropertyGetter(typeof(Item), nameof(Item.Weight));
        }

        internal static void Invalidate()
        {
            _cacheValid = false;
        }

        [PatchPostfix]
        private static void Postfix(ref float __result)
        {
            ApplyMultiplier(ref __result);
        }

        internal static void ApplyMultiplier(ref float weight)
        {
            if (!Singleton<GlobalConfiguration>.Instantiated)
            {
                return;
            }

            Profile profile = GetSessionProfile();
            if (profile == null)
            {
                return;
            }

            weight *= GetMultiplier(profile.Experience);
        }

        internal static Profile GetSessionProfile()
        {
            return ((IProfileSession)ClientAppUtils.GetClientApp()?.Session)?.Profile;
        }

        private static float GetMultiplier(int experience)
        {
            if (_cacheValid && experience == _cachedExperience)
            {
                return _cachedMultiplier;
            }

            int level = ProfileInfo.GetLevel(experience);
            int steps = level / Plugin.LevelsPerStep.Value;
            float reduction = steps * Plugin.ReductionPerStep.Value * 0.01f;
            reduction = Mathf.Min(reduction, Plugin.MaxReduction.Value * 0.01f);

            _cachedMultiplier = Mathf.Clamp01(1f - reduction);
            _cachedExperience = experience;
            _cacheValid = true;
            return _cachedMultiplier;
        }
    }

    // Launcher overrides Item.Weight, so the base getter patch never sees it.
    internal class LauncherWeightPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.PropertyGetter(typeof(Launcher), nameof(Launcher.Weight));
        }

        [PatchPostfix]
        private static void Postfix(ref float __result)
        {
            WeightPatch.ApplyMultiplier(ref __result);
        }
    }

    internal class ExperiencePatch : ModulePatch
    {
        private static bool _hasTrackedExperience;
        private static int _trackedExperience;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.PropertySetter(typeof(Profile), nameof(Profile.Experience));
        }

        [PatchPostfix]
        private static void Postfix(int value)
        {
            int previousLevel = _hasTrackedExperience
                ? ProfileInfo.GetLevel(_trackedExperience)
                : -1;
            int currentLevel = ProfileInfo.GetLevel(value);

            _trackedExperience = value;
            _hasTrackedExperience = true;

            if (previousLevel >= 0 && previousLevel != currentLevel)
            {
                WeightRefresher.Apply();
            }
        }
    }
}
