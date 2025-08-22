using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private bool isGameActive;

    [SerializeField] private GameObject grabbedBread;
    [SerializeField] private BreadType selectedBread;
    [SerializeField] private bool hasBreadOnHand;
    [SerializeField] private Material[] breadMaterials;

    private SpawnManager spawnManager;

    void Start()
    {
        isGameActive = true;
        spawnManager = GameObject.Find("Spawn Manager").GetComponent<SpawnManager>();
        spawnManager.StartWave(1);
    }

    public bool IsGameActive()
    {
        return isGameActive;
    }

    public bool IsHandEmpty()
    {
        return !hasBreadOnHand;
    }

    public BreadType GetGrabbedBreadType()
    {
        return selectedBread;
    }

    public void SetGrabbedBread(BreadType breadType)
    {
        Renderer renderer = grabbedBread.GetComponent<Renderer>();

        switch (breadType)
        {
            case BreadType.WhiteBread:
                renderer.material = breadMaterials[0];
                break;
            case BreadType.Wholemeal:
                renderer.material = breadMaterials[1];
                break;
            case BreadType.RyeBread:
                renderer.material = breadMaterials[2];
                break;
        }
        hasBreadOnHand = true;
        grabbedBread.SetActive(true);
    }

    public void ResetGrabbedBread()
    {
        hasBreadOnHand = false;
        grabbedBread.SetActive(false);
    }

}
