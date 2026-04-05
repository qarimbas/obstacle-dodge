using UnityEngine;

public class Mover : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Translate(Vector3.forward * 10f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
