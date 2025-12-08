using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float dropSpeed = -2f;

    void Update()
    {
        
        if (gameObject.CompareTag("Clock"))
        {
            transform.Rotate(0, 180 * Time.deltaTime, 0); 
        }



        transform.Translate(0, this.dropSpeed * Time.deltaTime, 0);
        if (transform.position.y < -1.0f)
        {
            Destroy(gameObject);
        }
        
        
    }





}

