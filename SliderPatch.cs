using System;
using HarmonyLib;
using Studio;
using UnityEngine.UI;

namespace HS2_StudioDefaultGuideSize
{
    /// <summary>
    /// キャラクターを選んだときに、FK と IK のパネルにあるスライダーの位置を、
    /// 実際のガイドの大きさに合わせる。
    /// </summary>
    internal static class SliderPatch
    {
        // スライダーの位置を合わせている間は true
        private static bool _syncing;

        internal static void Apply(Harmony harmony)
        {
            // パネルのクラスは非公開なので、名前で探す
            Patch(harmony, AccessTools.Inner(typeof(MPCharCtrl), "FKInfo"), nameof(FkPanelUpdated));
            Patch(harmony, AccessTools.Inner(typeof(MPCharCtrl), "IKInfo"), nameof(IkPanelUpdated));
        }

        private static void Patch(Harmony harmony, Type panel, string panelUpdated)
        {
            harmony.Patch(AccessTools.Method(panel, "OnValueChangedSize"),
                prefix: new HarmonyMethod(typeof(SliderPatch), nameof(SkipWhileSyncing)));
            harmony.Patch(AccessTools.Method(panel, "UpdateInfo"),
                postfix: new HarmonyMethod(typeof(SliderPatch), panelUpdated));
        }

        // 位置を合わせるだけのときは、ガイドの大きさを変えない
        private static bool SkipWhileSyncing()
        {
            return !_syncing;
        }

        private static void FkPanelUpdated(Slider ___sliderSize, OCIChar _char)
        {
            if (_char.listBones.Count > 0) Sync(___sliderSize, _char.listBones[0].scaleRate);
        }

        private static void IkPanelUpdated(Slider ___sliderSize, OCIChar _char)
        {
            if (_char.listIKTarget.Count > 0) Sync(___sliderSize, _char.listIKTarget[0].scaleRate);
        }

        private static void Sync(Slider slider, float size)
        {
            _syncing = true;
            try
            {
                slider.value = size;
            }
            finally
            {
                _syncing = false;
            }
        }
    }
}
