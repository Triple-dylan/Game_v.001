using Cinemachine;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class CameraShakeHook : MonoBehaviour
    {
        [SerializeField] private CinemachineImpulseSource impulseSource;

        public void Shake(float amplitude)
        {
            if (impulseSource == null)
            {
                return;
            }

            impulseSource.GenerateImpulse(amplitude);
        }
    }
}
