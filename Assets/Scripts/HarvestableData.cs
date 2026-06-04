using UnityEngine;

[CreateAssetMenu(fileName = "HarvestableData", menuName = "Scriptable Objects/Harvestable Data")]
public class HarvestableData : ScriptableObject
{
    public string harvestableName;
    public int harvestableValue;
    public GameObject harvestableModel;
}
