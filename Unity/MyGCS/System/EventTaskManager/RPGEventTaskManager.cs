using System;
using UnityEngine;

using UniRx;
using System.Collections.Generic;
using System.Collections;
using System.Threading.Tasks;

namespace GameCommonSystem_V8
{
    /// <summary>
    /// RPGで起こるイベントタスクを登録・管理し、
    /// 逐次各クラスへ通知して実行するクラス
    /// </summary>
    public abstract class RPGEventTaskManager : IRPGEventTaskManage , IRPGEventTriggerObserve{
        
        /// <summary>
        /// WebGL上で非同期処理の代行するためのオブジェクト
        /// </summary>
        protected ICoroutineOrderable coroutineHandler;


        /// <summary>
        /// イベントタスクを蓄積するためのキュー
        /// </summary>
        protected Queue<RPGEventTask> taskList;


        /// <summary>
        /// イベントタスクの生成依頼をLoadへ通知するSubject
        /// </summary>
        protected Subject<SEventTaskData> eventTaskSubject;

        /// <summary>
        /// イベントタスクの生成依頼をLoadへ
        /// 通知するSubject読み取り専用
        /// </summary>
        public IObservable<SEventTaskData> EventTaskSubject
        {
            get{return eventTaskSubject;}    
        }

        /// <summary>
        /// 現在実行中のタスクを格納するためのパラメータ
        /// </summary>
        protected RPGEventTask currentTask = null;


        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="sceneUpdateManager">マイフレームのUpdateタイミングを通知するためのクラス</param>
        /// <param name="coroutineHandler">WebGLでも非同期処理をするためのクラス</param>
        public RPGEventTaskManager( ISceneUpdateManage sceneUpdateManager , ICoroutineOrderable coroutineHandler )
        {
            taskList = new Queue<RPGEventTask>();
            eventTaskSubject = new Subject<SEventTaskData>();
            this.coroutineHandler = coroutineHandler;

            //マイフレームごとに1つタスクの実行
            sceneUpdateManager.SceneLateUpdateSubject
            .Subscribe(_ =>
            {
                RunEventTask();
            });
        }


        /// <summary>
        /// イベントを発行するオブジェクトを登録するための関数
        /// </summary>
        /// <param name="trigger">イベントタスクを発行するオブジェクト</param>
        public virtual void ObseveRPGEventTrigger(IRPGEventTriggerObservable trigger)
        {
            trigger.EventTriggerSubject
            .Subscribe(eventData =>
            {
                //デバッグログ
                Debug.Log( "RPGEventTaskManager：タスクの生成依頼" );
                Debug.Log( "ID：" + eventData.EventId );
                Debug.Log( "Type：" + eventData.EventType );

                //タスクの生成を依頼する
                eventTaskSubject.OnNext(eventData);
            });
        }
        

        /// <summary>
        /// 生成されたイベントタスクの受け取り用関数
        /// </summary>
        /// <param name="eventTask">Loaderから生成されたイベントタスク</param>
        public virtual void AddEventTask(RPGEventTask eventTask)
        {

            //デバッグログ
            Debug.Log( "RPGEventTaskManager：生成されたタスクの受け取り" );
            Debug.Log( "ID：" + eventTask.EventId );
            Debug.Log( "Type：" + eventTask.EventType );

            //受け取ったタスクをリストに格納
            taskList.Enqueue(eventTask);   
        }


        /// <summary>
        /// キューに格納されている一番古いタスクを取り出し実行する
        /// </summary>
        protected virtual void RunEventTask(){
            //タスクが実行中か確認
            if(currentTask is not null) return;

            //実行可能なタスクがあるかどうか確認
            if(taskList.Count == 0) return;

            //リストから一番古いタスクを一つ抜き取る
            currentTask = taskList.Dequeue();

            //タスクの終了を監視する
            currentTask.TaskFinishSubject
            .Subscribe( _ => {
                FinishRunTask();
            } );

            //タスクを実行する
            coroutineHandler.OrderStartCoroutine(currentTask.RunRPGEventTask());
        }


        /// <summary>
        /// タスク終了時の処理
        /// </summary>
        protected virtual void FinishRunTask()
        {
            Debug.Log("RPGEventTaskManager：FinishTask!");
            currentTask.Dispose();
            currentTask = null;
        }


    
    }   
}
