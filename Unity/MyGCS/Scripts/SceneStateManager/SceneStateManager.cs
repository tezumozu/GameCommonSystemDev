using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Zenject;
using UniRx;
using System;

/// <summary>
/// ゲーム開発用汎用ライブラリ
/// </summary>
namespace GameCommonSystem_V8{

    /// <summary>
    /// シーンの状態を管理するためのマネージャ
    /// </summary>
    public class SceneStateManager : MonoBehaviour , ISceneStateManage
    {
        /// <summary>
        /// 初期化の状態を管理するマネージャ
        /// </summary>
        [Inject]
        InitSceneStateManager InitState;


        /// <summary>
        /// インゲーム状態を管理するマネージャ
        /// </summary>
        [Inject]
        InGameSceneStateManager InGameState;


        /// <summary>
        /// シーンロードを管理するマネージャ
        /// </summary>
        [Inject]
        ISceneLoadManage SceneLoadState;


        /// <summary>
        /// 現在のシーンの進行状態を記録し通知するためのパラメータ
        /// </summary>
        /// <value>現在のシーンの進行状態を記録するためのパラメータ</value>
        private ReactiveProperty<ESceneState> currentState = new ReactiveProperty<ESceneState>();

        /// <summary>
        /// 現在のシーンの進行状態を記録し通知するためのパラメータ
        /// </summary>
        /// <value>現在のシーンの進行状態を記録し通知するためのパラメータ</value>
        public IReadOnlyReactiveProperty<ESceneState> CurrentState {
            get { return currentState; } 
        }


        /// <summary>
        /// スタート関数
        /// </summary>
        private void Start(){

            //各Stateの終了を監視 （SceneLoadは監視不要）
            InitState.FinishStateSubject
                    .Subscribe( _ =>
                    {
                        Debug.Log("SceneStateManager：Finish State [ Init ]");
                        currentState.Value = ESceneState.InGame;
                        StartCoroutine(InGameState.StartSceneState());
                    });

            
            InGameState.FinishStateSubject
                    .Subscribe( _ =>
                    {
                        Debug.Log("SceneStateManager：Finish State [ InGame ]");
                        currentState.Value = ESceneState.SceneLoad;
                        StartCoroutine(SceneLoadState.StartSceneLoad());
                    });

            //InitStateの開始
            currentState.Value = ESceneState.Init;
            StartCoroutine(InitState.StartSceneState());
        }


    }
}
