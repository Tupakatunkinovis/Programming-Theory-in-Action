using System.Collections;
using UnityEngine;

public abstract class Toaster : MonoBehaviour
{
    protected GameManager gameManager;
    [SerializeField] protected GameObject fireVFXGameObject;

    [SerializeField] protected float toastTime;
    [SerializeField] protected bool isToasting, isRepairing;

    [SerializeField] protected int uses;
    [SerializeField] protected int usesBeforeRepairIsNeeded;
    [SerializeField] protected int repairTime;

    [SerializeField] protected AudioClip fireClip, dingClip;

    protected UnityEngine.Color color;

    public Toaster()
    {
        
    }

    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    public virtual void TurnOn()
    {
        Debug.Log($"{this.name} toaster is now on.");

        fireVFXGameObject.GetComponent<ParticleSystem>().Play();
        fireVFXGameObject.GetComponent<AudioSource>().loop = true;
        fireVFXGameObject.GetComponent<AudioSource>().clip = fireClip;
        fireVFXGameObject.GetComponent<AudioSource>().Play();

    }

    public virtual void TurnOff()
    {
        Debug.Log($"{this.name} toaster is now off.");

        fireVFXGameObject.GetComponent<ParticleSystem>().Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        fireVFXGameObject.GetComponent<AudioSource>().loop = false;
        fireVFXGameObject.GetComponent<AudioSource>().clip = dingClip;
        fireVFXGameObject.GetComponent<AudioSource>().Play();

        if (uses >= usesBeforeRepairIsNeeded)
        {
            Debug.Log("Repair is needed for: " + name + ", repairing...");
            StartCoroutine(Repairing());
        }
    }

    protected virtual void OnMouseDown()
    {
        Debug.Log("OnMouseDown on: " + gameObject.name);
        if (gameManager.IsGameActive() && !gameManager.IsHandEmpty() && !isToasting && !isRepairing)
        {
            TurnOn();
            uses++;

            BreadType breadType = gameManager.GetGrabbedBreadType();

            switch (breadType)
            {
                case BreadType.WhiteBread:
                    uses++;
                    break;
                case BreadType.Wholemeal:
                    uses += 2;
                    break;
                case BreadType.RyeBread:
                    uses += 3;
                    break;
            }

            gameManager.ResetGrabbedBread();
            StartCoroutine(Toasting());
        }
        else if (!gameManager.IsHandEmpty())
            Debug.Log("There is no bread on hand!");
        else if (isRepairing)
            Debug.Log(name + " is being repaired!");
    }

    protected IEnumerator Toasting()
    {
        yield return new WaitForSeconds(toastTime);
        TurnOff();
    }

    protected IEnumerator Repairing() {
        isRepairing = true;
        Renderer renderer = gameObject.GetComponent<Renderer>();
        color = renderer.material.color;
        renderer.material.color = Color.green;

        yield return new WaitForSeconds(repairTime);

        isRepairing = false;
        GetComponent<Renderer>().material.color = color;
    }

}