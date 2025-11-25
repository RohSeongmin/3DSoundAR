using UnityEngine;

public class Delete : MonoBehaviour
{
    public GameObject pref;

    public void Onclicked()
    {
        Destroy(pref);
    }
}
