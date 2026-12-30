#if NDMF
using nadena.dev.ndmf;
using UnityEngine;
using VGC.Localization.Avatar;
using VRC.SDKBase;

[assembly: ExportsPlugin(typeof(VGC.Gimmicks.Avatar.RemoveEditorOnlyComponentsPlugin))]

namespace VGC.Gimmicks.Avatar
{
    /// <summary>
    /// 役目の終わった VGC のエディタ専用コンポーネントを、Avatar Optimizer(AAO)の前に、ビルド中のアバターから外す。
    /// VRChat の SDK が IEditorOnly を消すのは AAO より後なので、残しておくと AAO が
    /// 「未知のコンポーネント」と警告し、その物の最適化も控えてしまう。
    /// </summary>
    internal sealed class RemoveEditorOnlyComponentsPlugin : Plugin<RemoveEditorOnlyComponentsPlugin>
    {
        public override string QualifiedName => "vgc.gimmicks.remove-editor-only";
        public override string DisplayName => "VGC Remove Editor Only Components";

        protected override void Configure()
        {
            // AAO が無いプロジェクトでは、BeforePlugin の指定は無視される
            InPhase(BuildPhase.Optimizing)
                .BeforePlugin("com.anatawa12.avatar-optimizer")
                .Run("VGC Remove Editor Only Components", ctx =>
                {
                    foreach (var component in ctx.AvatarRootObject.GetComponentsInChildren<MonoBehaviour>(true))
                    {
                        if (IsFinished(component))
                            Object.DestroyImmediate(component);
                    }
                });
        }

        // Missing Script は null で返るので、どの型にも当たらない。
        // 設定用のコンポーネント(IGimmickSettings)は、SDK がどのみち消すもの(IEditorOnly)だけを外す。
        private static bool IsFinished(MonoBehaviour component)
        {
            return component is GimmickMarker ||
                   component is GimmickInstaller ||
                   component is LocalizedMenuLabels ||
                   component is LocalizationExMenu ||
                   (component is IGimmickSettings && component is IEditorOnly);
        }
    }
}
#endif
