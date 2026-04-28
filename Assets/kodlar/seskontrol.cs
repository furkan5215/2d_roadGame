using UnityEngine;

public class seskontrol:MonoBehaviour
{
    public  AudioSource ses;
    arabahareket yb;
    
    private void Start()
    {
        //ses.Play();
        yb = FindFirstObjectByType<arabahareket>();
        
       
      
    }
    private void Update()
    {
        

        if(yb == null)
        {
            yb = FindFirstObjectByType<arabahareket>();
            return;
        }
       if(yb.olduMu == true)
        {
            ses.Stop();
            
        }
    }
}
