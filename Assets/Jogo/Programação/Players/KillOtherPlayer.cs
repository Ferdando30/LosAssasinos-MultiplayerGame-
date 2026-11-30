using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class KillOtherPlayer : NetworkBehaviour
{
    [Header("Imagem do botão")]
    public Image KillBtnImage;

    private Animator animator;
    private Transform playerLocal;

    private List<Collider2D> PlayerKillCollider = new List<Collider2D>();

    private Rigidbody2D rbTarget;
    private NetworkObject playerTarget;
    AudioManager AudioManagerObj;

    //public NetworkVariable<bool> RbChecker = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
     private void Awake()
    {
        AudioManagerObj = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void EncontrarPlayerLocal()
    {
        if (playerLocal != null)
            return;

        foreach (NetworkObject player in FindObjectsByType<NetworkObject>(FindObjectsSortMode.None))
        {
            if (player.IsOwner && player.CompareTag("Player"))
            {
                playerLocal = player.transform;
                animator = player.GetComponent<Animator>();
                break;
            }
        }
    }

    private void EncontrarHitboxOutroPlayer()
    {
        PlayerKillCollider.Clear();

        foreach (NetworkObject player in FindObjectsByType<NetworkObject>(FindObjectsSortMode.None))
        {
            if (player.IsOwner)
            {
                continue;
            }

            foreach (Collider2D hitbox in player.GetComponentsInChildren<Collider2D>(true))
            {
                if (hitbox.CompareTag("PlayerKillBox"))
                {
                    PlayerKillCollider.Add(hitbox);
                    break;
                }
            }
        }
    }

    private void EnterKillZone()
    {
        EncontrarPlayerLocal();
        EncontrarHitboxOutroPlayer();
        if (playerLocal == null || PlayerKillCollider == null)
            return;

        bool InsidePlayerKillBox = false;

        if (playerLocal != null)
        {
            foreach (Collider2D hitbox in PlayerKillCollider)
            {
                if (hitbox == null || !hitbox.enabled || !hitbox.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (hitbox.OverlapPoint(playerLocal.position))
                {
                    InsidePlayerKillBox = true;
                    playerTarget = hitbox.GetComponentInParent<NetworkObject>();
                    if (playerTarget != null)
                        rbTarget = playerTarget.GetComponent<Rigidbody2D>();
                    break;
                }
            }
        }
        PlayerMask mask = playerLocal.GetComponent<PlayerMask>();
        KillBtnImage.enabled = InsidePlayerKillBox && mask != null && mask.HasMask.Value;
    }

    public void killOtherPlayer()
    {
        if (playerTarget == null || playerLocal == null)
            return;

        PlayerMask mask = playerLocal.GetComponent<PlayerMask>();

        if (mask == null || !mask.HasMask.Value)
            return;

        NetworkObject attacker =
            playerLocal.GetComponent<NetworkObject>();

        if (attacker == null)
            return;

        animator.SetBool("Kill", true);
        AudioManagerObj.SFXPlay(AudioManagerObj.kill);
        StartCoroutine(ResetKillAnimation());

        FreezeTargetRpc(
            new NetworkObjectReference(playerTarget),
            new NetworkObjectReference(attacker)
        );

    }

    private IEnumerator ResetKillAnimation()
    {
        yield return new WaitForSeconds(0.8f);
        animator.SetBool("Kill", false);
    }

    private void Update()
    {
        EnterKillZone();
    }


    [Rpc(SendTo.Server)]
    private void FreezeTargetRpc(
    NetworkObjectReference targetReference,
    NetworkObjectReference attackerReference)
    {
        if (!targetReference.TryGet(out NetworkObject target))
            return;

        if (!attackerReference.TryGet(out NetworkObject attacker))
            return;

        PlayerFreeze freeze = target.GetComponent<PlayerFreeze>();

        if (freeze == null)
            return;

        freeze.SetFrozenServer(true, attacker);
    }
}