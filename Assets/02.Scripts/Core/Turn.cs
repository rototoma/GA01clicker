using UnityEngine;

public class Turn : MonoBehaviour
{
    public Transform Cube;

    private void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));
    }
}