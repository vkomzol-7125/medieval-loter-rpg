using UnityEngine;

public class LootChest : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public Collider2D triggerCollider;
    public bool isOpened = false;
    public int minItems = 1;
    public int maxItems = 3;

    public void Initialize()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();

        triggerCollider = GetComponent<Collider2D>();
        if (triggerCollider == null)
        {
            var col = gameObject.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.5f, 1.5f);
        }

        animator = GetComponent<Animator>();
        gameObject.layer = LayerMask.NameToLayer("Interactable");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpened) return;
        var player = other.GetComponent<PlayerController>();
        if (player != null && Input.GetKey(KeyCode.E))
        {
            OpenChest(player);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isOpened) return;
        var player = other.GetComponent<PlayerController>();
        if (player != null && Input.GetKeyDown(KeyCode.E))
        {
            OpenChest(player);
        }
    }

    private void OpenChest(PlayerController player)
    {
        isOpened = true;
        if (animator != null) animator.SetTrigger("Open");
        if (spriteRenderer != null) spriteRenderer.color = Color.gray;

        var inventory = player.GetComponent<PlayerInventory>();
        if (inventory == null) return;

        int itemCount = Random.Range(minItems, maxItems + 1);
        for (int i = 0; i < itemCount; i++)
        {
            var item = LootSystem.GenerateRandomItem("", "", player.GetComponent<PlayerProgression>()?.level ?? 1, 30);
            if (item != null)
                inventory.AddItem(item);
        }

        int credits = Random.Range(50, 200);
        inventory.AddCredits(credits);
    }
}