using System.Collections;
using UnityEngine;

public class ShaderWarmer : MonoBehaviour {
    [Tooltip("Drag all your explosion/effect prefabs here")]
    public GameObject[] effectsToWarm;

    void Start() {
        StartCoroutine(WarmUpRoutine());
    }

    IEnumerator WarmUpRoutine() {
        // 1. Create a parent object to keep things organized
        GameObject warmUpContainer = new GameObject("ShaderWarmUpContainer");

        // 2. Loop through every effect you want to warm up
        foreach (GameObject prefab in effectsToWarm) {
            // Spawn the object
            GameObject obj = Instantiate(prefab, warmUpContainer.transform);

            // IMPORTANT: Place it in front of the camera so the GPU sees it
            // Assuming this script is on the Camera, or reference the camera main
            obj.transform.position = Camera.main.transform.position + (Camera.main.transform.forward * 5f);

            // IMPORTANT: Make it microscopic so the player doesn't notice it
            obj.transform.localScale = Vector3.one * 0.0001f;

            // Optional: Disable Audio/Colliders so it doesn't make noise or kill the player
            var audios = obj.GetComponentsInChildren<AudioSource>();
            foreach (var a in audios) a.enabled = false;

            var colliders = obj.GetComponentsInChildren<Collider>();
            foreach (var c in colliders) c.enabled = false;

            // For Particle Systems, we need to force them to "act" to trigger the shader
            var ps = obj.GetComponentInChildren<ParticleSystem>();
            if (ps != null) {
                ps.Stop();
                ps.Emit(1); // Force one particle to render
            }
        }

        // 3. Wait for the frame to finish rendering. 
        // The GPU creates the shaders during this frame.
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame(); // Sometimes safer to wait 2 frames

        // 4. Cleanup: Destroy everything
        Destroy(warmUpContainer);
    }
}