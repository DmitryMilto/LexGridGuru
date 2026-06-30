using UnityEngine;

namespace Client.Tools
{
    public class DevGameObject : MonoBehaviour
    {
        private void Awake()
        {
#if !RT_DEV
        gameObject.SetActive(false);
#endif
        }
    }
}