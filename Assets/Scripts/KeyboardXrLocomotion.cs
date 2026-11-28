using UnityEngine;
using UnityEngine.InputSystem;
using Unity.XR.CoreUtils;

public sealed class KeyboardXrLocomotion : MonoBehaviour
{
    [SerializeField] float speed = 2.5f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        var origin = Object.FindObjectOfType<XROrigin>();
        if (origin != null && origin.GetComponent<KeyboardXrLocomotion>() == null)
            origin.gameObject.AddComponent<KeyboardXrLocomotion>();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        Vector2 input = Vector2.zero;
        if (keyboard.wKey.isPressed) input.y += 1f;
        if (keyboard.sKey.isPressed) input.y -= 1f;
        if (keyboard.dKey.isPressed) input.x += 1f;
        if (keyboard.aKey.isPressed) input.x -= 1f;
        if (input.sqrMagnitude < 0.001f)
            return;

        input = Vector2.ClampMagnitude(input, 1f);
        var forward = Camera.main != null ? Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized : transform.forward;
        var right = Camera.main != null ? Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up).normalized : transform.right;
        transform.position += (forward * input.y + right * input.x) * speed * Time.deltaTime;
    }
}
