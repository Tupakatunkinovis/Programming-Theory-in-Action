using UnityEngine;
using System.Collections;

public class PremiumToaster : Toaster
{
    [Header("Premium Toaster variables")]
    [SerializeField] ParticleSystem flameColorParticleSystem;
    [SerializeField] private bool instantRepairAvailable;

    private ParticleSystem.MinMaxGradient particleSystemColor;

    public PremiumToaster()
    {
    }

    public override void TurnOff()
    {
        base.TurnOff();

        if (isRepairing)
        {
            instantRepairAvailable = false;
            int random = Random.Range(1, 4);
            if (random == 3)
            {
                instantRepairAvailable = true;

                fireVFXGameObject.GetComponent<ParticleSystem>().Play();
                particleSystemColor = flameColorParticleSystem.main.startColor;

                ParticleSystem.MainModule main = flameColorParticleSystem.main;
                main.startColor = Color.green;
                
            }
            Debug.Log($"Instantrepair: {instantRepairAvailable}, {random}");
        }
        
    }

    protected override void OnMouseDown()
    {
        base.OnMouseDown();

        if (isRepairing && instantRepairAvailable)
        {
            StopAllCoroutines();
            isRepairing = false;
            GetComponent<Renderer>().material.color = color;

            ParticleSystem.MainModule main = flameColorParticleSystem.main;
            main.startColor = particleSystemColor;

            fireVFXGameObject.GetComponent<ParticleSystem>().Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            uses = 0;
        }
    }

}
