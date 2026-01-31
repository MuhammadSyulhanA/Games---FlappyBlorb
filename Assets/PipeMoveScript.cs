using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed;
    public float deadZone = -40;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime; // bakal bergeser terus ke kiri, musti dikali delta time, biar pergeseran leboh smooth, interval

        // jika dia lewat di sebelah kiri edgesnya, maka bakal dihapus
        if (transform.position.x < deadZone) {
            Debug.Log("pipe deleted");
            Destroy(gameObject);
        }
    }
}
