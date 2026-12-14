using UnityEngine;

public class SlowMotion : MonoBehaviour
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
    }
    protected virtual void OnCollect()
    {
        Debug.Log("Velocdade reduzida pela metade");
        player.powerspeed = 0.5f;
        Invoke("Delay", 2f);
    }
    protected virtual void Delay()
    {
        Debug.Log("Velocidade voltou ao normal");
        player.powerspeed = 1f;
        Destroy(gameObject);
    }

}
