using UnityEngine;

[CreateAssetMenu(fileName = "SceneConfig", menuName = "Scene Management/Scene Configuration")]
public class SceneDataConfigurator : ScriptableObject
{
    [System.Serializable]
    public class SceneInfo
    {
        public string sceneName;
        public string displayName;
        public Sprite previewImage;
        public bool requiresConfirmation;
    }

    public SceneInfo[] scenes;

    public SceneInfo GetSceneInfo(string sceneName)
    {
        foreach (var scene in scenes)
        {
            if (scene.sceneName == sceneName)
                return scene;
        }
        return null;
    }
    
    public bool SetSceneInfo(string sceneName, string newDisplayName)
    {
        foreach (var scene in scenes)
        {
            if (scene.sceneName == sceneName)
            {
                scene.displayName = newDisplayName;
                return true;
            }
        }
        return false;
    }
}