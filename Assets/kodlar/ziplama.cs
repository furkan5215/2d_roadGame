using UnityEngine;

public class ziplama : MonoBehaviour
{
    //Tanitmalar
    public float ziplamagucu = 7f;
    bool yerdeMi = true;
    public bool yerdeM;

    //Animatore ve rigibibadye ulaşmak için
    Animator anim;
    Rigidbody2D rb;

    //Karekter yere temas etttiginde yerdeMi degeri true olur
    private void OnCollisionEnter2D(Collision2D temas)
    {
        if (temas.gameObject.tag == "alt")
        {
            //Debug.Log("şuan yere temas var");
            yerdeMi = true;

            yerdeM=false;
            //Debug.Log(yerdeM);
        }
    }
    
    void Start()
    {
        yerdeMi = true;
        yerdeM = false;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        anim.SetBool("yerdeM", yerdeM);
        //Debug.Log(yerdeM);
     
    }

    void Update()
    {
        if (UnityEngine.InputSystem.Pointer.current.press.wasPressedThisFrame && yerdeMi)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, ziplamagucu);
            yerdeMi=false;
            yerdeM = true;
            //Debug.Log(yerdeM);
        }
        anim.SetBool("yerdeM", yerdeM);
    }

}