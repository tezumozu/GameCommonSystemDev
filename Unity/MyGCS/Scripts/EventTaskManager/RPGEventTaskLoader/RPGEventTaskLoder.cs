using System;
using System.Collections;

using UniRx;

namespace GameCommonSystem_V8
{
    public abstract class RPGEventTaskLoader{

        protected IRPGEventTaskManage rpgEventTaskManager;
        protected IDisposable rpgEventTaskManagerDisposable;
        

        public RPGEventTaskLoader(IRPGEventTaskManage rpgEventTaskManager , EEventType eventType , ICoroutineOrderable coroutineHandler)
        {
            //イベントタスク発行を監視
            this.rpgEventTaskManager = rpgEventTaskManager;
            
            rpgEventTaskManagerDisposable = this.rpgEventTaskManager.EventTaskSubject
            .Where(eventData => eventData.EventType == eventType)
            .Subscribe(eventData =>
            {
                //タスク読み込み用のコルーチンを開始
                coroutineHandler.OrderStartCoroutine(LoadEventTask(eventData));
            });
        }


        protected abstract IEnumerator LoadEventTask(SEventTaskData taskData);

    }

}