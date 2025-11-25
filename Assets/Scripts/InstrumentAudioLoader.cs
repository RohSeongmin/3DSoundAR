using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class InstrumentAudioLoader : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip audioClip;
    public GameObject menu;
    private void Reset()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        audioSource.playOnAwake = false;
        audioSource.Stop();
        audioSource.clip = audioClip;
        InstrumentManager.Register(this);
    }

    public void Play()
    {
        if (audioSource.clip == null) return;
        if (!audioSource.isPlaying)
        {
            if (audioSource.time > 0f) audioSource.UnPause();
            else audioSource.Play();
        }
    }

    public void ResetP()
    {
        if (audioSource.clip == null) return;
        if (audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else audioSource.Stop();
    }

    public void Stop()
    {
        if (audioSource.clip == null) return;
        else audioSource.Pause();
    }
    public void SelectAudio()
    {
        NativeFilePicker.PickFile((path) =>
        {
            if (string.IsNullOrEmpty(path))
                return;

            StartCoroutine(LoadAudio(path));
        },
        new string[] { "audio/*" });
    }

    private IEnumerator LoadAudio(string path)
    {
        string uri = "file://" + path;

        UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.UNKNOWN);
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Fail to load autdio: " + req.error);
            yield break;
        }

        AudioClip clip = DownloadHandlerAudioClip.GetContent(req);
        audioSource.clip = clip;
        InstrumentManager.ResetAll();
        menu.SetActive(false);
    }
}
