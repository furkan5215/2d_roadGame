using UnityEngine;
using UnityEngine.SceneManagement;


public class buttonKod : MonoBehaviour
{
    menuKontrol oe;
    arabahareket ab;
    gameover tp;
    seskontrol ss;

    private void Start()
    {
        tp = FindFirstObjectByType<gameover>();
;       oe = FindFirstObjectByType<menuKontrol>();
        ab = FindFirstObjectByType<arabahareket>();
        ss = FindFirstObjectByType<seskontrol>();
        ss.ses.Play();
    }
    public void sifirla()
    {
        yoketme.skor = 0;
        Time.timeScale = 1f;
        if(ab == null)
        {
            ab = FindFirstObjectByType<arabahareket>();
        }
        
        //oe.ayarPaneli.SetActive(false);
        menuKontrol.ilkGiris = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
       
    }
    public void cikis()
    {
        //Debug.Log("cıkıs calisti");

        menuKontrol.ilkGiris = true;
        yoketme.skor = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
       

    }

    

}
