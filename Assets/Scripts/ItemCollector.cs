using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemCollector : MonoBehaviour
{
    private int paricki = 0;

    [SerializeField] private Text ParickiText;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Paricka"))
        {
            Destroy(collision.gameObject);
            paricki++;
            ParickiText.text = "Coins: " + paricki;
        }
    }
}
