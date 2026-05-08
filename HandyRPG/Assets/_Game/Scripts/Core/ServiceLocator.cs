using UnityEngine;

namespace HandyRPG.Core
{
    /// <summary>
    /// Simple ServiceLocator singleton to find managers at runtime.
    /// Attach this to a GameObject in the Boot scene and mark DontDestroyOnLoad.
    /// </summary>
    public class ServiceLocator : MonoBehaviour
    {
        public static ServiceLocator Instance { get; private set; }

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        public T Get<T>() where T : Component
        {
            return FindObjectOfType<T>();
        }
    }
}
