using UnityEngine;

public class DamageDealer : MonoBehaviour
{

    public int damage = 10;
    public string targetTag = "Player";
    private Transform ownerRoot;

    private void Awake()
    {
        ownerRoot = transform.root;
    }

    public void OnTriggerEnter(Collider other)
    {
        Transform targetRoot = other.transform.root;

        if (targetRoot == ownerRoot)
            return;

        if (!targetRoot.CompareTag(targetTag))
            return;

        PlayerHealth targetHealth = targetRoot.GetComponent<PlayerHealth>();

        if (targetHealth != null)
        {
            Debug.Log("Enemy hit the player for " + damage + " damage.");
            targetHealth.TakeDamage(damage);
        }
        else
        {
            Debug.LogWarning("PlayerHealth component not found on the target.");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
