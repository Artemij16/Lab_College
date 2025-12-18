using UnityEngine;

public class TrampolineSpawner : MonoBehaviour
{
    public GameObject trampolinePrefab;
    public int numberOfTrampolines = 5;
    public float spacing = 5f;

    void Start()
    {
        SpawnTrampolines();
    }

    void SpawnTrampolines()
    {
        for (int i = 0; i < numberOfTrampolines; i++)
        {
            GameObject trampoline;

            if (trampolinePrefab != null)
            {
                trampoline = Instantiate(trampolinePrefab);
            }
            else
            {
                trampoline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                trampoline.transform.localScale = new Vector3(5f, 0.5f, 25f);
                trampoline.AddComponent<BoxCollider>();
            }

            float randomXOffset = Random.Range(-2f, 2f);
            trampoline.transform.position = new Vector3(i * spacing + randomXOffset, 0, 0);

            float randomYRotation = Random.Range(0f, 360f);
            trampoline.transform.rotation = Quaternion.Euler(50f, randomYRotation, 0f);

            Rigidbody rb = trampoline.AddComponent<Rigidbody>();
            rb.isKinematic = true;
        }
    }
}
