using System;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UniRx;

namespace GameCommonSystem_V8{
    /// <summary>
    /// インゲームの状態を管理するために必要な機能を実装するインターフェース
    /// </summary>
    public interface IInGameStateManage
    {
        /// <summary>
        /// 現在の状態を通知するためのリアクティブプロパティ用のゲッター
        /// </summary>
        /// <value>読み取り専用のリアクティブプロパティ</value>
        public IReadOnlyReactiveProperty<EInGameState> CurrentState{get;}
        
        /// <summary>
        /// 状態変化のオーダーを行う監視対象を受け取るための関数
        /// </summary>
        /// <param name="order"></param>
        public void ObserveInGameStateChangeOrder(IInGameStateChangeOrdable order);

    }

}