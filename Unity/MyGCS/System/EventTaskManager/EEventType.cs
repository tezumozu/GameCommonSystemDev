using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameCommonSystem_V8{
    
    /// <summary>
    /// ゲーム上で発生するイベントのタイプを定義するEnum
    /// </summary>
    [Serializable]
    public enum EEventType{
        DebugLog,
        SceneLoading
    }
}
