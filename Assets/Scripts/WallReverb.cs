using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(AudioReverbFilter))]
[RequireComponent(typeof(AudioEchoFilter))]

public class WallReverb : MonoBehaviour
{

    public LayerMask wallLayer;
    public float maxDistance = 20f;

    private AudioReverbFilter reverb;
    private AudioEchoFilter echo;
    private AudioSource audioSource;
    private Transform listener;

    void Awake()
    {
        reverb = GetComponent<AudioReverbFilter>();
        echo = GetComponent<AudioEchoFilter>();
        audioSource = GetComponent<AudioSource>();
        listener = Camera.main.transform;

        audioSource.spatialBlend = 1f;
    }

    void Update()
    {
        if (!listener) return;

        int roomSize = (int)GameObject.Find("Room").transform.localScale.y;


        reverb.reverbLevel = -1000f + (roomSize - 1) * 500f;

        Vector3[] dirs = { Vector3.up, Vector3.down, Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
        float minDistance = maxDistance;

        for (int i = 0; i < dirs.Length; i++)
        {
            if (Physics.Raycast(transform.position, dirs[i], out RaycastHit hit, maxDistance, wallLayer))
                minDistance = Mathf.Min(minDistance, hit.distance);
        }

        echo.delay = Mathf.Lerp(0.05f, 0.5f, minDistance / maxDistance);
        Vector3 localPos = listener.InverseTransformPoint(transform.position);
        audioSource.panStereo = Mathf.Clamp(localPos.x / maxDistance, -1f, 1f);
    }
    
}