using UnityEngine;

public class Spelare : MonoBehaviour
{
    public float moveSpeed = 5f;
    
    //Denna ska du spawna in i v�rlden p� studiem�l 2:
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
                //Instansiera thingToSpawn p� din egen position och rotation. 
                Instantiate(thingToSpawn, this.transform.position, this.transform.rotation);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Fiende")
        {
            //Kalla p� fiendens funktion "SetPoints(po�ng)"
            point_Script.instance.SetPoints(1);
            Debug.Log("Hit: " + other);
        }
    }
}
