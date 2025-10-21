using UnityEngine;

public class Spelare : MonoBehaviour
{
    public float moveSpeed = 5f;

    //Denna ska du spawna in i v�rlden p� studiem�l 2:
    public GameObject thingToSpawn;
    public float life = 3;
    

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        }
        
        if (Input.GetKey(KeyCode.A))
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        }
        
        if (Input.GetKey(KeyCode.S))
        {
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;
        }
        
        if (Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;
        }

        
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!GameObject.Find("Canvas(Clone)"))
            {
                Instantiate(thingToSpawn, transform.position, transform.rotation);
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Fiende")
        {
            life -= 1;
            Debug.Log("Life: " + life);
            
            if(life <= 0)
            {
                Debug.Log("Game Over!");
                Destroy(this);
            }
        }
    }
}
