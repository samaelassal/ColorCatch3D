using UnityEngine;  

public class Rotator : MonoBehaviour
{
    
    void Start()
    {
        
    }

    //  Called once per frame
    void Update()
    {
       
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    }
}
