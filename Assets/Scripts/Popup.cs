using UnityEngine;

public class Popup : MonoBehaviour
{
    public bool popon;
    public GameObject popup_window;
    void Start()
    {
        popup_window.SetActive(false);
        popon = false;
    }

    public void OnClicked()
    {
        if (popon)
        {
            popup_window.SetActive(false);
            popon = false;
        }
        else
        {
            popup_window.SetActive(true);
            popon = true;
        }
    }
}
