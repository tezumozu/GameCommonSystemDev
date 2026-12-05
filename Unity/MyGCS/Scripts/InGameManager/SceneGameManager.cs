using System;
using UnityEngine;
using System.Collections;

using UniRx;
using UniRx.Triggers;

namespace GameCommonSystem_V8
{
    /// <summary>
    /// シーン中のインゲームの状態を管理するためのクラス
    /// </summary>
    public abstract class SceneGameManager : InGameSceneStateManager , IInGameStateManage{

        /// <summary>
        /// 現在のインゲームの状態を表すパラメータ
        /// 変更時に変更を通知するSubjectでもある
        /// </summary>
        protected ReactiveProperty<EInGameState> currentState;
        
        /// <summary>
        /// 現在のインゲームの状態を表す読み取り専用パラメータ
        /// 変更時に変更を通知するSubjectでもある
        /// </summary>
        /// <value>読み取り専用 currentState</value>
        public IReadOnlyReactiveProperty<EInGameState> CurrentState {
            get { return currentState; } 
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SceneGameManager(){
            currentState = new ReactiveProperty<EInGameState>();
            currentState.Value = EInGameState.Loading;
        }

        /// <summary>
        /// 状態の管理を開始するコルーチン
        /// </summary>
        /// <returns></returns>
        public override IEnumerator StartSceneState(){
            
            Debug.Log("SceneGameManager：Start InGameState");
            
            //状態をフリーに更新
            currentState.Value = EInGameState.Free;

            yield return null;

        }

        /// <summary>
        /// 状態変化のオーダーをリクエスト監視対象を受け付ける関数
        /// </summary>
        /// <param name="order">監視対象となるオブジェクト</param>
        public virtual void ObserveInGameStateChangeOrder(IInGameStateChangeOrdable order){
            order.ChangeStateSubject
                .Subscribe(nextState =>
                {
                    //状態を変更する
                    changeState(nextState);

                    //シーンロードの場合はInGameStateを終了
                    if (nextState == EInGameState.SceneLoading){
                        //InGame状態の終了を通知
                        finishStateSubject.OnNext(Unit.Default);
                        finishStateSubject.OnCompleted();
                    }

                });
        }

        /// <summary>
        /// インゲームの状態を更新する関数
        /// </summary>
        /// <param name="nextState">遷移先の状態を表すenum</param>
        protected virtual void changeState(EInGameState nextState)
        {
            currentState.Value = nextState;
        }

    }
}
