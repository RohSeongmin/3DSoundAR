using TMPro;
using UnityEngine;

public class Instrument : MonoBehaviour
{
    public string inst_name;

    public TMP_Text[] texts;

    public void GiveName()
    {
        if(texts != null)
        {
            foreach(TMP_Text text in texts)
            {
                text.text = inst_name;
            }
        }
    }
}
