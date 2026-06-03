using System.Collections.Generic;
using UnityEngine;

public class terrainComportement : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private GameObject[] segmentPrefabs;
    [SerializeField] private int activeSegments = 5;
    [SerializeField] private float segmentLength = 20f;
    [SerializeField] private float despawnZ = -20f; // derrière la caméra

    private readonly List<Transform> segments = new();

    void Start()
    {
        float z = 0f;
        for (int i = 0; i < activeSegments; i++)
        {
            segments.Add(Spawn(z));
            z += segmentLength;
        }
    }

    void Update()
    {
        float delta = speed * Time.deltaTime;

        foreach (var seg in segments)
            seg.Translate(Vector3.back * delta, Space.World);

        Transform first = segments[0];
        if (first.position.z <= despawnZ)
        {
            float newZ = segments[^1].position.z + segmentLength;
            first.position = new Vector3(0f, 0f, newZ);
            segments.RemoveAt(0);
            segments.Add(first); // il repasse en queue de liste
        }
    }

    Transform Spawn(float z)
    {
        var prefab = segmentPrefabs[Random.Range(0, segmentPrefabs.Length)];
        var seg = Instantiate(prefab, new Vector3(0f, 0f, z), Quaternion.identity, transform);
        return seg.transform;
    }
}
