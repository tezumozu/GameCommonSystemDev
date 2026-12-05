using System;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UniRx;

namespace GameCommonSystem_V8{

    public interface ISceneUpdateManage
    {
        public IObservable<Unit> SceneUpdateSubject{get;}
        public IObservable<Unit> SceneLateUpdateSubject{get;}

    }

}