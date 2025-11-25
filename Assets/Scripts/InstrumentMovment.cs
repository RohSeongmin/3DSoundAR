using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

public class InstrumentMovement : MonoBehaviour
{
    public GameObject Movement;
    public GameObject MenuMenu;
    public Transform Inst;
    public GameObject current;
    public bool on = false;
    private void Awake()
    {
        Movement.SetActive(false);
        MenuMenu = GameObject.Find("Room/Menu");
        Inst = GameObject.Find("Instruments").transform;
        on = false;
    }

    public void Onclicked()
    {
        foreach (Transform child in Inst)
        {
            Renderer rend = child.GetComponent<Renderer>();
            if (child == null) continue;
            if (!on)
            {
                if (child.gameObject != current)
                {
                    child.gameObject.SetActive(false);
                }
            }
            else 
            {
                child.gameObject.SetActive(true);
            }
        }
        if (on)
        {
            on = false;
            Movement.SetActive(false);
            MenuMenu.SetActive(true);
        }
        else
        {
            on = true;
            Movement.SetActive(true); 
            MenuMenu.SetActive(false);
        }
    }

}