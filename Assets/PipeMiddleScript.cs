using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public LogicScript logic;
    // Start is called before the first frame update
    void Start()
    {
        // buat ambil function dari logicscript
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // kenapa 3, karna disini kita mau exactly collide dengan layernya bird, jadi di layer bird, tambahin dulu 
        if (collision.gameObject.layer == 3) {
            logic.addScore(1);
        }
        
    }
}
