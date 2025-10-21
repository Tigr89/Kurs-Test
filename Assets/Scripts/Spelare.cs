using UnityEngine;

public class Spelare : MonoBehaviour
{
    public float moveSpeed = 5f;
    
    //Denna ska du spawna in i världen på studiemål 2:
    public GameObject thingToSpawn;

    void Start()
    {
        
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
                Instantiate(thingToSpawn, transform.position, transform.rotation);
                
                //Instansiera thingToSpawn på din egen position och rotation. 
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Fiende")
        {
            other.GetComponent<Fiende>().SetPoints(10);
            other.GetComponent<Fiende>().enemyHealth = 10;
            //Kalla på fiendens funktion "SetPoints(poäng)"
        }
    }
}
