using System;
using System.Collections;

using UniRx;


namespace GameCommonSystem_V8{

    /// <summary>
    /// シーンの状態を表し、状態に応じた処理を実行するクラス
    /// </summary>    
    public abstract class SceneState
    {
        /// <summary>
        /// 状態の終了を通知するためのSubject
        /// </summary>
        protected Subject<Unit> finishStateSubject;

        /// <summary>
        /// finishStateSubject用 読み取り専用 ゲッター
        /// </summary>
        /// <value>  </value>
        public IObservable<Unit> FinishStateSubject
        {
            get{ return finishStateSubject; }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SceneState()
        {
            finishStateSubject = new Subject<Unit>();
        }

        /// <summary>
        /// シーン状態における処理を実行するコルーチン
        /// </summary>
        /// <returns></returns>
        public abstract IEnumerator StartSceneState();
    }

}
