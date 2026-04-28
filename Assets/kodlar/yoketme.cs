using TMPro;
using UnityEngine;

public class yoketme : MonoBehaviour
{
    public static int skor = 0;
    public TMP_Text skorTablosu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        skor++;
        skorTablosu.text = skor.ToString();
    }
}
