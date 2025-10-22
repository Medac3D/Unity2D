using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb; //variable para controlar el cuerpo rigido
    public float speed = 3f;
    public float movHor = 0f;
    public bool isGrounderFloor = true;
    public bool isGrounderFront = false;
    //Permite saber cuando nuestro personaje esta tocando el suelo
    public LayerMask groundLayer;

    public float frontGrndRayDist = 0.25f;
    public float floorChecky = 0.52f;
    public float frontchech = 0.51f;
    public float frontDist = 0.001f;

    public int scoreGiv = 45;
    private RaycastHit2D hit;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Game.obj.gamePaused)
        {
            
            return;
        }
        //Evitar caer
        isGrounderFloor = (Physics2D.Raycast(new Vector3(transform.position.x, transform.position.y - floorChecky, transform.position.z),
        new Vector3(movHor,0,0), frontGrndRayDist, groundLayer));
        if (isGrounderFloor)
            movHor = movHor * -1;
        //chocar con la pared
        if (Physics2D.Raycast(transform.position, new Vector3(movHor, 0, 0),frontchech, groundLayer))
            movHor = movHor * -1;

        //chocar con el enemigo
        hit = Physics2D.Raycast(new Vector3 (transform.position.x + movHor*frontchech, transform.position.y, transform.position.z),
        new Vector3(movHor, 0, 0), frontDist);

        if (hit != null)
            if (hit. transform != null)
            if (hit.transform.CompareTag("Enemy"))
            movHor = movHor * -1;
            
    }
    private void FixedUpdate()
    {
        rb.velocity = new Vector2(movHor*speed, rb.velocity.y);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        //Da�ar al player
        if(collision.gameObject.CompareTag("Player"))
        {
            //Da�ar al player
            Player.obj.getDamage();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Distruir al enemigo
        if (collision.gameObject.CompareTag("Player"))
        {
            AudioManager.obj.playEnemyHit();
            getKilled();
        }
    }
    private void getKilled()
    {
        FXManager.obj.showPop(transform.position);//Efectos pop 
        gameObject.SetActive(false);
    }

}
