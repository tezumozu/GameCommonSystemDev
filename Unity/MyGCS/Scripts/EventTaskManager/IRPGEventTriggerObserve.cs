using UnityEngine;

namespace GameCommonSystem_V8{
    
    /// <summary>
    /// RPGイベントトリガーの監視機能を
    /// 実装するインターフェース
    /// </summary>
    public interface IRPGEventTriggerObserve 
    {
        /// <summary>
        /// 監視対象を追加するための関数
        /// </summary>
        /// <param name="trigger">監視対象となるRPGイベントトリガー</param>
        public void ObseveRPGEventTrigger(IRPGEventTriggerObservable trigger);
    }
}
