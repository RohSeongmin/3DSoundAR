using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class RoomSlider : MonoBehaviour
{ 
    TMP_Text txt;
    public Slider slider;
    public GameObject room;
    public void Awake()
    {
        slider.onValueChanged.AddListener(ChangeSlider);
        txt = GetComponent<TMP_Text>();
    }

    public void ChangeSlider(float value)
    {
        txt.text = ((int) value).ToString();
        room.transform.localScale = new Vector3(1.5f, 1f, 1f) * value;
    }
}
