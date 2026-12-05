using System.Collections.Generic;
using UnityEngine;

namespace VGC.Gimmicks
{
    /// <summary>
    /// 導入 UI(<see cref="GimmickInstallerEditor.DrawGimmickList"/>)の行の中、ボタン列の下に、ギミックが自分の UI を描く。
    /// 設定ウィンドウを開かなくても選べるようにしたいもの(プリセットの選択など)に使う。
    /// ギミックの Editor アセンブリに、これを実装したクラスを置くだけでよい
    /// (登録は要らない。導入 UI が型から探して呼ぶ)。
    ///
    /// 引数なしのコンストラクタが要る。インスタンスは 1 つだけ作って使い回すので、状態は持たないこと。
    ///
    /// 例: 入れたプレハブにあるコンポーネントの値を、一覧から変える
    /// <code>
    /// public class MyGimmickRowGUI : IGimmickRowGUI
    /// {
    ///     public bool Applies(GimmickSetting setting) => setting.name == "MyGimmick";
    ///
    ///     public void OnRowGUI(GimmickSetting setting, GameObject root, IReadOnlyList&lt;GameObject&gt; instances)
    ///     {
    ///         if (instances.Count == 0 || instances[0] == null) return;
    ///         var so = new SerializedObject(instances[0].GetComponentInChildren&lt;MyInstaller&gt;());
    ///         EditorGUILayout.PropertyField(so.FindProperty("_preset"));
    ///         so.ApplyModifiedProperties();
    ///     }
    /// }
    /// </code>
    /// </summary>
    public interface IGimmickRowGUI
    {
        /// <summary>
        /// この UI が、そのギミックのものか。一覧の行ごとに描くたびに呼ばれるので、軽くすること
        /// (アセットの名前や参照を比べる程度)。
        /// </summary>
        bool Applies(GimmickSetting setting);

        /// <summary>
        /// 行の中、ボタン列の下で呼ばれる。EditorGUILayout で描く。入れる前にも、入れた後にも呼ばれる。
        /// レイアウトと描画で同じものを描くこと: 入れた・外したかは <paramref name="instances"/> で判断し、
        /// アバターを自分で探し直さない(ボタンで入れた直後でも、その回の描画が終わるまでは前の状態で描く)。
        /// 値を変えるときは Undo に記録すること(SerializedObject を使えば記録される)。
        /// </summary>
        /// <param name="setting">描くギミック。文言の訳は <see cref="GimmickSetting.Table"/>。</param>
        /// <param name="root">入れる先。アバターならアバターのルート。</param>
        /// <param name="instances">入れる先にある、このギミックのプレハブ(入れていなければ空)。外した直後は破棄済みのものが入ることがある。</param>
        void OnRowGUI(GimmickSetting setting, GameObject root, IReadOnlyList<GameObject> instances);
    }
}
