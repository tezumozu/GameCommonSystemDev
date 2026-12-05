using System;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UniRx;

namespace GameCommonSystem_V8{

    /// <summary>
    /// インゲームの状態変化の依頼を実装するインターフェース
    /// </summary> 
    public interface IInGameStateChangeOrdable
    {
        /// <summary>
        /// 依頼するためのSubject
        /// </summary>
        /// <value>読み込み専用のSubjectクラス</value>
        public IObservable<EInGameState> ChangeStateSubject{get;}

    }

}