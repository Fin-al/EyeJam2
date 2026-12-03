using FMODUnity;
using UnityEngine;
 

public class sensoring : MonoBehaviour
{
    public Transform target;
    public EventReference cosa;
    private FMOD.Studio.EventInstance soundInstance;
    private void Awake()
    {
        soundInstance = RuntimeManager.CreateInstance(cosa);
        RuntimeManager.AttachInstanceToGameObject(soundInstance, transform);
    }
    void Update()
    {
        if (target != null)
        {

            transform.LookAt(target);

        }
    }
    public void playSound()
    {
        soundInstance.start();
    }
    public void ShutUp()
    {
        if (soundInstance.isValid())
        {
            soundInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            soundInstance.release();
        }
    }
}
