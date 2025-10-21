using UnityEngine;
using UnityEngine.UIElements;

public class Fiende : MonoBehaviour
{
    private int points;
    private float Fiendespeed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        points = 0;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * Fiendespeed * Time.deltaTime);
    }

    public void SetPoints(int p)
    {
        points += p;
        point_Script.instance.SetPoints(1);
    }
    public void OriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
    }
}
