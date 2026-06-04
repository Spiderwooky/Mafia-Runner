using UnityEngine;

public class HarvestableComportement : MonoBehaviour
{
    public HarvestableData harvestableData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (harvestableData != null)
        {
            LoadHarvestable();
        }
    }

    public void LoadHarvestable()
    {
        GameObject visuals = Instantiate(harvestableData.harvestableModel);
        visuals.transform.SetParent(transform);
        visuals.transform.localPosition = Vector3.zero;

    }

    public int GetValue()
    {
        return harvestableData.harvestableValue;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
