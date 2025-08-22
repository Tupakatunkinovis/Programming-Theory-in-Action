using UnityEngine;

public enum BreadType
{
    WhiteBread,
    Wholemeal,
    RyeBread
}

public class Bread : MonoBehaviour
{
    public BreadType breadType; // Enum para asignar desde el Inspector
    
    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    private void OnMouseDown()
    {
        if (gameManager.IsHandEmpty())
        {
            gameManager.SetGrabbedBread(breadType);
            Destroy(gameObject);
        }
    }

}


