using System;
using UniRx;
namespace GameCommonSystem_V8
{
    /// <summary>
    /// EventTaskの発行を監視する関数を実装するインターフェース
    /// </summary>
    public interface IRPGEventTriggerObservable{
        public IObservable<SEventTaskData> EventTriggerSubject{get;}
    }
}