using UnityEngine;

namespace TimaGO.Input
{
    public enum ControlScheme { Touch, Tilt }

    public struct CarInputState
    {
        public float steer;
        public float throttle;
        public float brake;
        public bool handbrake;
        public bool nitro;
    }

    public sealed class CarInput : MonoBehaviour
    {
        public ControlScheme controlScheme = ControlScheme.Touch;
        public float tiltSensitivity = 1.8f;
        public bool invertTilt;
        public CarInputState State { get; private set; }

        void Update()
        {
            var mobile = MobileInputController.Instance;
            float steer = 0f;
            float throttle = 0f;
            float brake = 0f;
            bool handbrake = false;
            bool nitro = false;

            if (mobile != null)
            {
                steer = mobile.Steer;
                throttle = mobile.Gas ? 1f : 0f;
                brake = mobile.Brake ? 1f : 0f;
                handbrake = mobile.Handbrake;
                nitro = mobile.Nitro;
            }

            if (controlScheme == ControlScheme.Tilt)
            {
                float tilt = UnityEngine.Input.acceleration.x * tiltSensitivity;
                steer = Mathf.Clamp(invertTilt ? -tilt : tilt, -1f, 1f);
            }

#if UNITY_EDITOR
            steer = Mathf.Abs(UnityEngine.Input.GetAxis("Horizontal")) > Mathf.Abs(steer) ? UnityEngine.Input.GetAxis("Horizontal") : steer;
            throttle = UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.UpArrow) ? 1f : throttle;
            brake = UnityEngine.Input.GetKey(KeyCode.S) || UnityEngine.Input.GetKey(KeyCode.DownArrow) ? 1f : brake;
            handbrake |= UnityEngine.Input.GetKey(KeyCode.Space);
            nitro |= UnityEngine.Input.GetKey(KeyCode.LeftShift);
#endif

            State = new CarInputState { steer = steer, throttle = throttle, brake = brake, handbrake = handbrake, nitro = nitro };
        }
    }
}
