using System;
using UnityEngine;

using UniRx;
namespace GameCommonSystem_V8
{   
    /// <summary>
    /// ゲーム上で発生するイベントを管理する機能を実装するinterface
    /// </summary>
    public interface IRPGEventTaskManage{

        /// <summary>
        /// 実行するイベントの情報を通知するSubject
        /// </summary>
        /// <value>実行するイベントの情報を通知するSubject</value>
        public IObservable<SEventTaskData> EventTaskSubject{get;}
        
        /// <summary>
        /// Loder側で生成したイベントタスクをマネージャで受け取るための関数
        /// </summary>
        /// <param name="eventTask">通知されたイベントの情報を元に生成したタスク</param>
        public void AddEventTask(RPGEventTask eventTask);
    }

}
