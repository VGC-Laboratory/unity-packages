using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace VGC.Gimmicks
{
    /// <summary>
    /// プロジェクトにある <see cref="IGimmickRowGUI"/> を探して呼ぶ。導入 UI が使う。
    /// </summary>
    public static class GimmickRowGUIs
    {
        private static List<IGimmickRowGUI> _guis;

        // 同じ例外を描くたびに出さないように、出したものを覚えておく
        private static readonly HashSet<string> Reported = new();

        /// <summary>
        /// そのギミックに当てはまる UI を、今の位置に描く。置いていないギミックでは何も描かない。
        /// </summary>
        public static void Draw(GimmickSetting setting, GameObject root, IReadOnlyList<GameObject> instances)
        {
            if (setting == null || root == null)
                return;

            foreach (var gui in Guis())
            {
                try
                {
                    if (gui.Applies(setting))
                        gui.OnRowGUI(setting, root, instances);
                }
                catch (ExitGUIException)
                {
                    // オブジェクトの選択欄などが投げる。GUI の流れの一部なので、そのまま上へ
                    throw;
                }
                catch (Exception e)
                {
                    // UI が落ちても、導入の操作は続けられるようにする
                    if (Reported.Add($"{gui.GetType().FullName}:{e.GetType().FullName}:{e.Message}"))
                        Debug.LogException(e);
                }
            }
        }

        // スクリプトをコンパイルし直すと static は作り直されるので、型の一覧は 1 回探せば足りる
        private static List<IGimmickRowGUI> Guis()
        {
            if (_guis != null)
                return _guis;

            _guis = new List<IGimmickRowGUI>();
            foreach (var type in TypeCache.GetTypesDerivedFrom<IGimmickRowGUI>().OrderBy(t => t.FullName, StringComparer.Ordinal))
            {
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
                    continue;

                try
                {
                    _guis.Add((IGimmickRowGUI)Activator.CreateInstance(type, true));
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[VGC] {type.FullName} を作れませんでした(引数なしのコンストラクタが要ります): {e.Message}");
                }
            }

            return _guis;
        }
    }
}
