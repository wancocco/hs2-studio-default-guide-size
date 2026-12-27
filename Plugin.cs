using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace HS2_StudioDefaultGuideSize
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    [BepInProcess("StudioNEOV2")]
    public class Plugin : BaseUnityPlugin
    {
        // アプリの初期値と、スライダーの範囲
        private const float DefaultSize = 0.5f;
        private const float MinSize = 0.1f;
        private const float MaxSize = 1f;

        /// <summary>FK のガイドのデフォルトの大きさ。F1 メニューで変更する。</summary>
        internal static ConfigEntry<float> FkSize;

        /// <summary>IK のガイドのデフォルトの大きさ。F1 メニューで変更する。</summary>
        internal static ConfigEntry<float> IkSize;

        private void Awake()
        {
            FkSize = BindSize("FK");
            IkSize = BindSize("IK");

            var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            harmony.PatchAll(typeof(NewGuidePatch));
            SliderPatch.Apply(harmony);
        }

        private ConfigEntry<float> BindSize(string key)
        {
            return Config.Bind("Size", key, DefaultSize,
                new ConfigDescription("Default size of the " + key + " guides for newly added characters and newly loaded scenes", new AcceptableValueRange<float>(MinSize, MaxSize)));
        }
    }
}
