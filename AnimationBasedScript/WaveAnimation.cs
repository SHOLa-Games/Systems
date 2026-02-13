using Unity.VisualScripting;
using UnityEngine;

namespace ScriptDrivenAnimation
{
    public class WaveAnimation : MonoBehaviour
    {
        [SerializeField] float speed = 5;
        [SerializeField] float amplitude = 2;
        void Update()
        {
            transform.position = new Vector3
                    (transform.position.x, transform.position.y + Mathf.Sin(Time.time * speed) * amplitude * Time.deltaTime, transform.position.z);
        }
    }
}