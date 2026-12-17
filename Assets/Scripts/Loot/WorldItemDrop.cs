using UnityEngine;

public class WorldItemDrop : MonoBehaviour
{
    public InstancedItem item;
    public SpriteRenderer spriteRenderer;
    public Collider2D triggerCollider;
    public float bobAmount = 0.2f;
    public float bobSpeed = 2f;
    private Vector3 startPos;

    public void Initialize(InstancedItem instancedItem)
    {
        item = instancedItem;
        var itemDef = DataLoader.GetItem(item.itemId);
        if (itemDef == null) { Destroy(gameObject); return; }

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();

        triggerCollider = GetComponent<Collider2D>();
        if (triggerCollider == null)
        {
            var col = gameObject.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;
        }

        startPos = transform.position;
        gameObject.layer = LayerMask.NameToLayer("Loot");
    }

    private void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobAmount;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            var inventory = player.GetComponent<PlayerInventory>();
            if (inventory != null && inventory.AddItem(item))
            {
                Destroy(gameObject);
            }
        }
    }
}