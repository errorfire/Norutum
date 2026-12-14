using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public GameObject ScreenEnd;
    public int MenuScene;
    public Vector2 pastPosition;
    public float velocity;
    public static Player instance;
    public float speedFoward;
    public float coins;
    public float powerspeed = 1f;

    public float imortal = 0;
    public Rigidbody rb;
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
        transform.Translate(transform.forward * speedFoward * Time.deltaTime * coins * powerspeed);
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
        if (imortal == 0)
        {
            ScreenEnd.SetActive(true);
            Invoke("Menu", 2f);
        }
    }
    private void Menu()
    {
        SceneManager.LoadScene(MenuScene);
    }

}
