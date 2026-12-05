using System;
using UnityEngine;

using UniRx;
using UniRx.Triggers;

using Zenject;

namespace GameCommonSystem_V8{
    
    public class SceneUpdateManager : MonoBehaviour , ISceneUpdateManage
    {

        [Inject]
        ISceneStateManage sceneStateManager;

        // Updateの更新を通知する
        Subject<Unit> sceneUpdateSubject = new Subject<Unit>(); 
        public IObservable<Unit> SceneUpdateSubject
        {
            get {
                return sceneUpdateSubject;
            }
        }

        // LateUpdateの更新を通知する
        Subject<Unit> sceneLateUpdateSubject = new Subject<Unit>(); 
        public IObservable<Unit> SceneLateUpdateSubject
        {
            get {
                return sceneLateUpdateSubject;
            }
        }

        
        void Start(){

            this.UpdateAsObservable()
                .Where(_ => sceneStateManager.CurrentState.Value == ESceneState.InGame)
                .Subscribe(_ => {
                    sceneUpdateSubject.OnNext(Unit.Default);
                });


            this.LateUpdateAsObservable()
                .Where(_ => sceneStateManager.CurrentState.Value == ESceneState.InGame)
                .Subscribe(_ => {
                    sceneLateUpdateSubject.OnNext(Unit.Default);
                });

        }
    }

}
