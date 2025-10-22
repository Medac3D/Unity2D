using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    //variable singleton
    public static Player obj;

    public int lives = 3; 
    public bool isGrounded = false; //El personaje esta tocando el suelo?
    public bool isMoving = false;
    public bool isImmune = false;

    //variables de velocidad
    public float speed = 5f;
    public float jumpForce = 7f;
    public float movHor;

    //variables de inmunidad
    public float immuneTimeCnt = 0f;
    public float immuneTime = 0.5f;

    //Permite saber cuando nuestro personaje esta tocando el suelo
    public LayerMask groundLayer;

    //Variable para saber si mi personaje esta tocando el suelo o no
    public float radius = 0.3f;
    public float groundRayDist = 0.5f;

    //variables privadas para acceder a las compoenentes de nuestro personaje
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spr;


    // Start is called before the first frame update
    void Awake()
    {
        obj = this;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Game.obj.gamePaused)
        {
            return;
        }
        movHor = Input.GetAxisRaw("Horizontal");

        isMoving = (movHor != 0f);

        isGrounded = Physics2D.CircleCast(transform.position, radius, Vector3.down, groundRayDist, groundLayer);

        if (Input.GetKeyDown(KeyCode.Space)) 
            Jump();

       
        anim.SetBool("isMoving", isMoving);
        anim.SetBool("isGrounded", isGrounded);

        flip(movHor);
    }
    private void FixedUpdate()
    {
        rb.velocity = new Vector2(movHor*speed, rb.velocity.y);
    }
    public void Jump()
    {
        if (!isGrounded) return;
        rb.velocity = Vector2.up * jumpForce;
        AudioManager.obj.playJump();
    }
    private void flip (float _xValue)
    {
        Vector3 escala = transform.localScale;
        if (_xValue < 0)
            escala.x = Mathf.Abs(escala.x) * -1;
        else 
        if (_xValue > 0)
            escala.x = Mathf.Abs(escala.x);
        transform.localScale = escala;
    }

    public void getDamage()
    {
        lives--;
         UIManager.obj.updateLives();
        AudioManager.obj.playHit();
        if (lives <= 0)
        {
            FXManager.obj.showPop(transform.position); //Efectos pop 
            Game.obj.gameOver();
        }
        //this.gameObject.SetActive(false); Desaparece esta función y agregamos la anterior FXMAGENAGER y la de GAME
    }
    public void addLive()
    {
        lives++;
        if (lives > Game.obj.maxlives)
            lives = Game.obj.maxlives;
    }

    void OnDestroy()
    {
        obj = null;
    }
}
