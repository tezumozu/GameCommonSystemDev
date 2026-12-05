using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameCommonSystem_V8{
    public class SceneLoadManager : RPGEventTaskLoader , ISceneLoadManage{

        /// <summary>
        /// ゲームマネージャ
        /// </summary>
        IInGameStateManage gameManager;
        /// <summary>
        /// 次の読み込み先を記録するための変数
        /// </summary>
        SEventTaskData nextSceneData;

        /// <summary>
        /// シーンロードの進捗を確認するための変数
        /// </summary>
        private AsyncOperation asyncLoad;

        protected bool isReservation = false;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="eventManager">IRPGEventTaskManagerインターフェースを実装したインスタンス</param>
        /// <param name="coroutineHander">コルーチンハンドラ</param>
        /// <param name="gameManager">IInGameStateManageを実装したゲームマネージャインスタンス</param>
        public SceneLoadManager(IRPGEventTaskManage eventManager , ICoroutineOrderable coroutineHander , IInGameStateManage gameManager) 
        : base(eventManager , EEventType.SceneLoading , coroutineHander)
        {
            this.gameManager = gameManager;
        }


        /// <summary>
        /// SceneLoadの準備のためのタスクを生成する
        /// 
        /// </summary>
        /// <param name="taskData">タスク実行に必要なデータ構造体</param>
        /// <returns></returns>
        protected override IEnumerator LoadEventTask(SEventTaskData taskData)
        {

            //読み込みがすでに予約済みか確認
            if (!isReservation){
                
                isReservation = true;
                nextSceneData = taskData;

                //タスクを生成
                var task = new SceneLoadSubTask();
                
                //GameManagerに生成したタスクを渡す
                gameManager.ObserveInGameStateChangeOrder(task);

                //EventManagerに生成したタスクを渡す
                rpgEventTaskManager.AddEventTask(task);
            }

            yield return null;
        }


        /// <summary>
        /// シーンを読み込むコルーチン
        /// </summary>
        /// <returns></returns>
        public IEnumerator StartSceneLoad(){

            //ログ出力
            Debug.Log(" SceneLoadManager：SceneLoadState 開始 ");
            Debug.Log(" SceneLoadManager：読み込み先 " + nextSceneData.EventId );


            //シーン読み込み開始
            asyncLoad = SceneManager.LoadSceneAsync(nextSceneData.EventId);

            asyncLoad.allowSceneActivation = false;

            //ローディング中は待機
            while( asyncLoad.progress < 0.9f ){
                yield return null;
            }

            asyncLoad.allowSceneActivation = true;
        }

    }
}
