using UnityEngine;
using UnityEngine.UIElements;

public class Fiende : MonoBehaviour
{
    public float moveSpeed = 2f;
    public int life = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * Time.deltaTime * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Bullet")
        {
           life -= 1;
           if(life <= 0)
           {
               Destroy(this.gameObject);
           }
        }
    }
}
