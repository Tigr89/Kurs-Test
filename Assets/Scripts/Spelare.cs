using UnityEngine;

public class Spelare : MonoBehaviour
{
    public float moveSpeed = 5f;
    public int points = 0;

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
                //Instansiera thingToSpawn på din egen position och rotation. 
            }
        }
    }
    public void SetPoints(int points = 0)
    {
        points += 1;
        point_Script.instance.SetPoints(1);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Fiende")
        {
            Debug.Log("HIT");
            //Kalla på fiendens funktion "SetPoints(poäng)"
            moveSpeed = 0f;
            other.transform.GetComponent<Fiende>().SetPoints(1);
        }
    }
}
