using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public bool isPlaying;

    public Image image;

    public Sprite play;
    public Sprite stop;
    public void Start()
    {
        if (image != null)
        {
            isPlaying = false;
            image.sprite = play;
        }
    }

    public void OnClicked()
    {
        if (isPlaying)
        {
            StopPlay();
        }
        else
        {
            StartPlay();
        }
    }
    public void StartPlay()
    {
        isPlaying = true;
        image.sprite = stop;
        InstrumentManager.PlayAll();
    }

    public void StopPlay()
    {
        isPlaying = false;
        image.sprite = play;
        InstrumentManager.StopAll();
    }

    public void ResetPlay()
    {
        InstrumentManager.ResetAll();
    }
}
