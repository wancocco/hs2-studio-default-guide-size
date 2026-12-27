using HarmonyLib;
using Studio;
using UnityEngine;

namespace HS2_StudioDefaultGuideSize
{
    /// <summary>キャラクターのガイドが作られたときに、F1 メニューで決めた大きさにする。</summary>
    [HarmonyPatch]
    internal static class NewGuidePatch
    {
        [HarmonyPostfix, HarmonyPatch(typeof(AddObjectAssist), "AddBoneGuide")]
        private static void AddBoneGuidePostfix(GuideObject __result)
        {
            __result.scaleRate = Plugin.FkSize.Value;
        }

        // 同じ名前の処理が3つあり、ほかの2つも最後にこれを呼ぶ
        [HarmonyPostfix, HarmonyPatch(typeof(AddObjectAssist), "AddIKTarget",
            typeof(OCIChar), typeof(IKCtrl), typeof(int), typeof(Transform), typeof(bool), typeof(Transform), typeof(bool))]
        private static void AddIKTargetPostfix(OCIChar.IKInfo __result)
        {
            __result.scaleRate = Plugin.IkSize.Value;
        }
    }
}
