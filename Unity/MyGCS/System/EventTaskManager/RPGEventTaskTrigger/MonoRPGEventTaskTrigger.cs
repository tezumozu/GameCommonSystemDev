using System;
using UnityEngine;
using UniRx;

using Zenject;

namespace GameCommonSystem_V8
{
    /// <summary>
    /// RPGイベントを発行するトリガークラス
    /// MonoBehaviour用
    /// </summary>
    public abstract class MonoRPGEventTaskTrigger :  MonoBehaviour , IRPGEventTriggerObservable
    {

        /// <summary>
        /// 自身を監視させるイベントタスクマネージャ
        /// </summary>
        [Inject]
        protected IRPGEventTriggerObserve rpgEventTaskManager;

        /// <summary>
        /// 自身が発行するイベントタスクデータ
        /// </summary>
        [SerializeField]
        protected SEventTaskData TaskData;

        /// <summary>
        /// イベントタスクの発行を通知するSubject
        /// </summary>
        protected Subject<SEventTaskData> eventTriggerSubject = new Subject<SEventTaskData>();

        /// <summary>
        /// イベントタスクの発行を通知するSubject
        /// 読み取り専用
        /// </summary>
        public IObservable<SEventTaskData> EventTriggerSubject
        {
            get{ return eventTriggerSubject; }
        }

        //イベントトリガーの監視を依頼する
        protected virtual void Start()
        {
            rpgEventTaskManager.ObseveRPGEventTrigger(this);
        } 

    }

}

