using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DeathZone : MonoBehaviour
{

    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
        
    }
}
