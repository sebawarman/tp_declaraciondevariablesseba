using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculos : MonoBehaviour
{

    public float num1 = 0f;
    public float num2 = 0f;
    public float resultado = 0f;

    // Start is called before the first frame update
    void Start()
    {
          resultado = num1 + num2;
        Debug.Log(resultado);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
