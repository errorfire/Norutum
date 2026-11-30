using UnityEngine;

public class Coins : MonoBehaviour
{
    public string CompareTag = "Player";
    private void OnTriggerEnter(Collider colision)
    {
        if (colision.transform.CompareTag(CompareTag)) { }
        Collect();
    }
    protected virtual void Collect()
    {
        Debug.Log("Moeda coletada");
        Destroy(gameObject);
        OnCollect();
    }
    protected virtual void OnCollect()
    {
        Player.instance.AddCoins();
    }
}