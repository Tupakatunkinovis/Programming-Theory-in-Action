using UnityEngine;
using UnityEngine.UIElements;

public class MoveRight : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField] private float speed = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        gameObject.transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}
