using UnityEngine;
using UnityEngine.UI;

public class menuKontrol : MonoBehaviour
{
    public GameObject anaPanel;
    public GameObject ayarPaneli;
    public Button oyanButton;
    public Button ayarlarButton;
    arabahareket aa;
    
    public static bool ilkGiris = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    seskontrol tb;
    void Start()
    {
        aa = FindFirstObjectByType<arabahareket>();
        tb = FindFirstObjectByType<seskontrol>();
        //tt = GetComponent<AudioSource>();
        //anaPanel.SetActive(true);
        Time.timeScale = 0f;
       
        ayarPaneli.SetActive(false);
        if (ilkGiris)
        {
            tb.ses.Stop();
            anaPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            // Sıfırla butonuna basıldıysa buraya girecek
            tb.ses.Play();
            //Debug.Log(tb.ses.ToString());
            anaPanel.SetActive(false);
            Time.timeScale = 1f;
        }



    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void oynaButton()
    {
        tb.ses.Play();
        anaPanel.SetActive(false);
        Time.timeScale = 1f;
        
    }

    public void ayarlarButon()
    {
        //anaPanel.SetActive(false);
        ayarPaneli.SetActive(true);

    }public void tamamBut()
    {
        ayarPaneli.SetActive(false);
    }

    
}
