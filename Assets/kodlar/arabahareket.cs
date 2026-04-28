using Unity.VisualScripting;
using UnityEngine;
using TMPro;
public class arabahareket : MonoBehaviour
{

    public  bool olduMu=false;
    float baslangicHiz = 5f;
    public Collider2D ustTaraf;
    public Collider2D altTaraf;
    //public TMP_Text skorTablosu;
    //private int skor=0;
    gameover tm;
    void Start()
    {

       pleyeryonet.hiz = baslangicHiz;
        tm = FindFirstObjectByType<gameover>();
        tm.gameOverPaneli.SetActive(false);
        //skorTablosu = FindFirstObjectByType<TMP_Text>();
        skorGuncelle();

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * pleyeryonet.hiz * Time.deltaTime);
        if (olduMu == true)
        {
            tm.gameOverPaneli.SetActive(true);
           
            
            

            
        }
        


}
    
    private void OnCollisionEnter2D(Collision2D temas)
    {
        if (temas.gameObject.tag == "yoketme")
        {
            
               
                Destroy(gameObject);
           
        }
        
        {
        if(temas.gameObject.tag == "mete")  
        {
            if(temas.otherCollider == altTaraf)
                {
                 Time.timeScale = 0f;
                 olduMu = true;
                 
                
                }
            
        }
        }
        


       
    }
    void skorGuncelle()
    {
        //skorTablosu.text = skor.ToString();
    }
    


}
