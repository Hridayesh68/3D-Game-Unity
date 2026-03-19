using UnityEngine;
using UnityEngine.UI;
public class ItemCollector : MonoBehaviour
{
    int coins=0;
    [SerializeField] Text coinsText;
     [SerializeField] AudioSource collect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            coins++;
            coinsText.text="Coins: "+coins;
            collect.Play();
        }
}
    // Update is called once per frame

}
