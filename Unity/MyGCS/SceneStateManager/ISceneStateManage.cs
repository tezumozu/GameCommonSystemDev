using System;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UniRx;

namespace GameCommonSystem_V8{

    /// <summary>
    /// シーンの状態遷移の通知を実装するインターフェース
    /// </summary>
    public interface ISceneStateManage
    {
        /// <summary>
        /// 状態の遷移を通知するReactivePropertyのゲッター
        /// </summary>
        /// <value>読み取り専用 ReactiveProperty</value>
        public IReadOnlyReactiveProperty<ESceneState> CurrentState{get;}

    }

}