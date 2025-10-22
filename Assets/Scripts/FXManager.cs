using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FXManager : MonoBehaviour
{
    //Tratamiendo de singleton a esta clase
    public static FXManager obj;

     public GameObject pop;

     void Awake()
     {
        obj = this;
     }

     //Función para poder invocar a nuestro efecto

     public void showPop(Vector3 pos)
    {
            pop.gameObject.GetComponent<Pop>().show(pos);
    }
     

    void OnDetroy()
    {
        obj = null;

    }

}
