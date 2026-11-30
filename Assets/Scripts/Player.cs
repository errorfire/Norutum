using UnityEngine;

public class Player : MonoBehaviour
{
    public Vector2 pastPosition;
    public float velocity;
    public static Player instance;
    public float speedFoward;
    public float coins;
    void Start()
    {

    }
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
    void Update()
    {
        transform.Translate(transform.forward * speedFoward * Time.deltaTime * coins);
        if (Input.GetMouseButton(0))
        {
            Move(Input.mousePosition.x - pastPosition.x);
        }
        pastPosition = Input.mousePosition;

    }
    public void Move(float speed)
    {
        transform.position += Vector3.right * Time.deltaTime * speed * velocity;
    }
    public void AddCoins()
    {
        coins++;
    }
    public void Kill()
    {
        Destroy(gameObject);
    }
}
