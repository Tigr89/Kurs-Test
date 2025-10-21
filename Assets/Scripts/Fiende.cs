using UnityEngine;
using UnityEngine.UIElements;

public class Fiende : MonoBehaviour
{
    public int enemyHP;
    public int points;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetPoints(int points = 0)
    {
        points += 1;
        point_Script.instance.SetPoints(1);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("HIT");
            point_Script.instance.SetPoints(1);
        }
    }

}
