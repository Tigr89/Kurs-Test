using UnityEngine;

public class Spelare : MonoBehaviour
{
    public float moveSpeed = 5f;
    //Denna ska du spawna in i världen på studiemål 2:
    public GameObject thingToSpawn;

    void Start()
    {
        {
            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
            if (transform.position.y <= -5.5f)
            {
                transform.position = new Vector3(Random.Range(-7, 7), 5.5f, 0);
            }
        }
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
        }
        
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
        }
        
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
        }
        
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        }
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!GameObject.Find("Canvas(Clone)"))
            {
                //Instansiera thingToSpawn på din egen position och rotation. 
                Instantiate(thingToSpawn, transform.position, Quaternion.identity);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Fiende")
        {
            //Kalla på fiendens funktion "SetPoints(poäng)"
            {
            other.transform.GetComponent<Fiende>().SetPoints(1);
            Destroy(gameObject);
            } 
        }
    }
}
