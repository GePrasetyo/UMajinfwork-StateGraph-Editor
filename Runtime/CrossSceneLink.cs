using System;

namespace Majinfwork.StateGraph {
    [Serializable]
    public struct CrossSceneLink {
        public string fieldName;
        public string targetGuid;
        public string sceneGuid;
    }
}
