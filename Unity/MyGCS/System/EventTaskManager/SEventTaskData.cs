using System;
using UnityEngine;

namespace GameCommonSystem_V8
{

    /// <summary>
    /// イベントタスクを生成するために必要な
    /// データをまとめるための構造体
    /// シリアライズ可能
    /// </summary> 
    [Serializable]
    public struct SEventTaskData{
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="Type">イベントタイプ</param>
        /// <param name="id">イベントに関係するID</param> 
        public SEventTaskData(EEventType Type , string id)
        {
            EventType = Type;
            EventId = id;
        }

        /// <summary>
        /// 変数：enum型のイベントタイプ
        /// </summary>
        public EEventType EventType;
        /// <summary>
        /// 変数：string型のイベントID
        /// </summary>
        public string EventId;
    }   
}
