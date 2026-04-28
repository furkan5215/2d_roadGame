using UnityEngine;

public class pleyeryonet : MonoBehaviour
{
    public static float hiz = 5f;
    public static float maxHiz = 9f;
    public static float artis = 0.1f;

    void Update()
    {
        if (hiz < maxHiz)
        {
            hiz += artis * Time.deltaTime ;
        }
    }
}