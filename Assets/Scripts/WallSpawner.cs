using UnityEngine;

public class WallSpawner : MonoBehaviour
{
    public int wallWidth = 5;
    public int wallHeight = 3;
    public float cubeSize = 1f;

    public Vector3 wallStartPosition;

    private bool wallCreated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !wallCreated)
        {
            CreateWall();
            wallCreated = true;
        }
    }

    void CreateWall()
    {
        for (int x = 0; x < wallWidth; x++)
        {
            for (int y = 0; y < wallHeight; y++)
            {
                Vector3 position = wallStartPosition +
                                   new Vector3(x * cubeSize, y * cubeSize, 0);

                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = position;
                cube.transform.localScale = Vector3.one * cubeSize;

                cube.isStatic = true;

                cube.transform.parent = transform;
            }
        }
    }
}
