using UnityEngine;
using UnityEngine.Audio;

public class DistanceEQ: MonoBehaviour
{
    public AudioMixer mixer;
    public float baseDistance = 1f;       
    public float maxDistance = 20f;       

    Transform cam;
    string eqName = "DistanceFG";     

    void Start()
    {
        cam = Camera.main.transform;      
    }

    void Update()
    {
        if (cam == null) return;

        float dist = Mathf.Clamp(Vector3.Distance(cam.position, transform.position), baseDistance, maxDistance);

        float distDB = 20f * Mathf.Log10(dist / baseDistance);
        float gainRatio = Mathf.Pow(10f, -distDB / 20f);
        mixer.SetFloat(eqName, gainRatio);
    }
}