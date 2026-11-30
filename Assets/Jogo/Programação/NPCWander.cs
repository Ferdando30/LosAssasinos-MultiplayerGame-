using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class NPCWander : MonoBehaviour
{

    public Rigidbody2D body;
    public float walkSpeed;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public List<RuntimeAnimatorController> sprites;

    public float minWalkTime = 1f;
    public float maxWalkTime = 2.5f;

    public float minIdleTime = 5f;
    public float maxIdleTime = 20f;

    public float obstacleCheckDistance = 0.5f;
    public LayerMask obstacleLayer;

    private Vector2 direction;
    private float timer;
    private bool walking = false;
    private bool atualFlipX;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;

        Debug.Log("NPC Awake Body Type: " + body.bodyType);
    }

    void Start()
    {
        NetworkRigidbody2D networkBody =
            GetComponent<NetworkRigidbody2D>();

        Debug.Log("Rigidbody Type: " + body.bodyType);
        Debug.Log("Rigidbody Enabled: " + body.simulated);
        Debug.Log("Network Rigidbody Enabled: " +
            (networkBody != null && networkBody.enabled));

        StartCoroutine(CheckRigidbody());

        RandomSkinRpc();
        StartIdle();
    }

    private System.Collections.IEnumerator CheckRigidbody()
    {
        yield return new WaitForSeconds(2f);

        Debug.Log("Rigidbody Type after 2 seconds: " + body.bodyType);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        
        if (timer < 0f)
        {
            if (walking)
            {
                StartIdle();
            }
            else
            {
                ChooseDirection();
            }
        }

        animator.SetFloat("Speed", walking ? 1f : 0f);

        if (direction.x != 0)
        {
            bool should_flip_x = direction.x < 0;

            if (should_flip_x != atualFlipX)
            {
                atualFlipX = should_flip_x;
                SetSpriteFlipRpc(should_flip_x);
            }
        }
    }

    private void FixedUpdate()
    {
        if (walking)
        {
            body.linearVelocity = direction * walkSpeed;
        }
        else
        {
            body.linearVelocity = Vector2.zero;
        }
    }

    [Rpc(SendTo.Server)]
    private void SetSpriteFlipRpc(bool flipX)
    {
        ApplySpriteFlipRpc(flipX);
    }

    [Rpc(SendTo.Everyone)]
    private void ApplySpriteFlipRpc(bool flipX)
    {
        spriteRenderer.flipX = flipX;
        atualFlipX = flipX;
    }

    private void StartIdle()
    {
        walking = false;
        direction = Vector2.zero;

        timer = Random.Range(minIdleTime, maxIdleTime);
    }

    private void ChooseDirection()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 newDirection = new Vector2(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f)
            ).normalized;

            RaycastHit2D hit = Physics2D.Raycast(
                body.position,
                newDirection,
                obstacleCheckDistance,
                obstacleLayer
            );

            if (!hit)
            {
                direction = newDirection;
                walking = true;
                timer = Random.Range(minWalkTime, maxWalkTime);
                return;
            }
        }

        StartIdle();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("NPC collided with: " + collision.gameObject.name);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Debug.Log("NPC touching: " + collision.gameObject.name);
    }

    [Rpc(SendTo.Everyone)]
    private void RandomSkinRpc()
    {
        animator.runtimeAnimatorController = sprites[Random.Range(0, sprites.Count)];
    }
}
