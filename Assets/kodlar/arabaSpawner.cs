using UnityEngine;

public class arabaSpawner : MonoBehaviour 
{
    public GameObject arabaPrefab;
    public float yer;

    private void Start()
    {
        InvokeRepeating("SpawnEt", 0.5f, Random.Range(2f, 4f));
    }
    

    void SpawnEt()
    {
        Vector3 pozisyon = new Vector3(yer, -3f, 0f);
        Instantiate(arabaPrefab, pozisyon, Quaternion.identity);
    }

    
}
