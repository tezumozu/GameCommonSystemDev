using System;
using System.Collections;
using UniRx;
namespace GameCommonSystem_V8
{
    /// <summary>
    /// RPGイベントを発行するトリガークラス
    /// 非ゲームオブジェクト用
    /// </summary>
    public abstract class RPGEventTaskTrigger : IRPGEventTriggerObservable{
        /// <summary>
        /// 自身が発行するイベントタスクデータ
        /// </summary>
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

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="rpgEventTaskManager">イベントタスクを管理するマネージャ</param>
        protected RPGEventTaskTrigger(IRPGEventTriggerObserve rpgEventTaskManager)
        {
            rpgEventTaskManager.ObseveRPGEventTrigger(this);
        }
    }
}