using System;
using System.Collections;
using UniRx;
using UnityEngine;


namespace GameCommonSystem_V8{

    /// <summary>
    /// シーンロードの準備を行うためのタスク
    /// </summary>
    public class SceneLoadSubTask : RPGEventTask , IInGameStateChangeOrdable{

        /// <summary>
        /// インゲームの状態の変更依頼を通知するsubject
        /// </summary>
        protected Subject<EInGameState> changeStateSubject = new Subject<EInGameState>();
        
        /// <summary>
        /// インゲームの状態の変更依頼を通知するsubject
        /// 読み込み専用のゲッター
        /// </summary>
        /// <value>読み取り専用 changeStateSubject</value>
        public IObservable<EInGameState> ChangeStateSubject
        {
            get { return changeStateSubject; }
        }

        /// <summary>
        /// タスクの実行を実装する関数
        /// </summary>
        public override IEnumerator RunRPGEventTask()
        {

            //デバッグ用
            Debug.Log(" SceneLoadPrepareTask：タスク実行\n" + "EventType：" + EventType + "\n" + "SceneId：" + EventId );

            //InGameStateをSceneLoadingに変更
            changeStateSubject.OnNext(EInGameState.SceneLoading);
            changeStateSubject.OnCompleted();

            //タスクの終了を通知
            taskFinishSubject.OnNext(Unit.Default);

            yield return null;

        }
    }
}
