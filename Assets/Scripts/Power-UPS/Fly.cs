using UnityEngine;

public class Fly : MonoBehaviour
{
    public Player player;
    public string CompareTag = "Player";
    private void OnTriggerEnter(Collider colision)
    {
        if (colision.transform.CompareTag(CompareTag)) { }
        Collect();
    }
    protected virtual void Collect()
    {
        GetComponent<MeshRenderer>().enabled = false;
        OnCollect();
        Invoke("Delay", 5f);
    }
    protected virtual void OnCollect()
    {
        Debug.Log("Você está voando");
        player.transform.position = new Vector3(transform.position.x, 5, transform.position.x);
        player.rb.useGravity = false;
    }
    protected virtual void Delay()
    {
        Debug.Log("Parou de voar");
        player.rb.useGravity = true;
        Destroy(gameObject);
    }

}
