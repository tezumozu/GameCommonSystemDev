using System;
using System.Collections;
using UnityEngine;
using UniRx;
using Zenject;
namespace GameCommonSystem_V8
{
    /// <summary>
    /// イベントタスクを表すオブジェクト
    /// </summary>
    public abstract class RPGEventTask : IDisposable{

        /// <summary>
        /// イベントに関連するIDの文字列
        /// </summary>
        /// <value>外部読み取り専用</value>
        public string EventId
        {
            get;
            protected set;
        }


        public EEventType EventType
        {
            get;
            protected set;
        }


        //タスクの終了を通知するSubject
        protected Subject<Unit> taskFinishSubject = new Subject<Unit>();

        public IObservable<Unit> TaskFinishSubject
        {
            get{return taskFinishSubject;}    
        }


        public abstract IEnumerator RunRPGEventTask();
        public virtual void Dispose(){
            taskFinishSubject.OnCompleted();
        }
    }
}