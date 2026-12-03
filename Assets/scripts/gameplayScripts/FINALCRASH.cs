using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FINALCRASH : MonoBehaviour
{
    public OutofBounds boolCheck;
    public EventReference cras, cosa;
    private FMOD.Studio.EventInstance c;
    private bool crashing;
    public GameObject crash, farm, sacryFarm;
    public GameObject black;
    public sensoring sound;

    private void Awake()
    {
        black.SetActive(false);
        c = RuntimeManager.CreateInstance(cras); 

    }

    private void Update()
    {
        
        if (boolCheck.final)
        {
        
            farm.SetActive(false);
            sacryFarm.SetActive(true);
            boolCheck.changeFinal();
            black.SetActive(true);
          //sound.playSound();
           
        }

        if (crashing)
        {
            crashing = false;
            crash.SetActive(true);
            Destroy(black);

            RuntimeManager.PlayOneShot(cras);
            Invoke("QuitGame", 3f);

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("crash") && !crashing)
        {
            crashing = true;
        }
    }

    private void crashes()
    {
        
       
        Invoke("QuitGame", 3f);
    }

    private void QuitGame()
    {
        playerData.instance.changePop(1);
        Application.Quit();
     
        
    }

    private void OnDestroy()
    {
        c.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        c.release();

        
    }
}
