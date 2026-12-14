using UnityEngine;

public class Imortal : MonoBehaviour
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
        Invoke("Delay", 2f);
    }
    protected virtual void OnCollect()
    {
        Debug.Log("Imortalidade adquirida");
        player.imortal = 1;
    }
    protected virtual void Delay()
    {
        Debug.Log("Imortalidade perdida");
        player.imortal = 0;
        Destroy(gameObject);
    }

}