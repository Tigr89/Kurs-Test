using UnityEngine;

public class attak : MonoBehaviour
{
    public float bulettspeed =10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 5);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * bulettspeed * Time.deltaTime);
    }
    
}
