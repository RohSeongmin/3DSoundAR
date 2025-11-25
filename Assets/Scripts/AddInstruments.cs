using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class AddInstruments : MonoBehaviour
{
    public GameObject[] prefabs;
    public TMP_Dropdown dropdown;
    public TMP_InputField inst_name;
    public Transform spawnPoint;
    public void OnClicked()
    {
        prefabs.Equals(dropdown.value);

        GameObject aninst = Instantiate(prefabs[dropdown.value], spawnPoint.position, spawnPoint.rotation);
        aninst.transform.SetParent(spawnPoint);
        Instrument inst = aninst.GetComponent<Instrument>();
        inst.inst_name = inst_name.text;
        inst.GiveName();
    }
}
