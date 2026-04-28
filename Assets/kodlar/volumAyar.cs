using UnityEngine;
using UnityEngine.UI;

public class volumAyar : MonoBehaviour
{
    public AudioSource ses;
    public Slider slider;

    void Start()
    {
        slider.value = ses.volume;
        slider.onValueChanged.AddListener(SesDegistir);
    }

    void SesDegistir(float deger)
    {
        ses.volume = deger;
    }
}