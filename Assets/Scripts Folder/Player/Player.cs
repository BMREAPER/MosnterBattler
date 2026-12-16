using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class Player : NetworkBehaviour
{
    public NetworkVariable<int> score = new NetworkVariable<int>(
         0,
         NetworkVariableReadPermission.Everyone,
         NetworkVariableWritePermission.Server
     );

    [Header("Networking")]
    [SerializeField] private NetworkAnimator networkAnimator;

    [Header("Animation")]
    [SerializeField] Animator animator;

    [Header("Camera")]
    [SerializeField] Camera playerCamera;
    [SerializeField] CameraController cameraController;
    private Camera OrginalCamera;

    [Header("Player Scripts")]
    [SerializeField] Interactable interactable;
    [SerializeField] PlayerMovement playerMovementControler;
    [SerializeField] PlayerHealth playerHealthControler;
    [SerializeField] PlayerWeapons playerWeaponsControler;
    [SerializeField] PlayerKinimatics playerKinimaticsControler;
    [SerializeField] PlayerAudioManager playerAudioManager;
    [SerializeField] PlayerUI playerUI;

    // Networked weapon selection
    private NetworkVariable<int> equippedWeaponIndex =
        new NetworkVariable<int>(
            0,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );


    public override void OnNetworkSpawn()
    {
        // Subscribe every player instance to weapon changes.
        equippedWeaponIndex.OnValueChanged += OnWeaponIndexChanged;

        // Equip the currently selected weapon on every client,
        // including the owning player and host.
        playerWeaponsControler.EquipWeaponAtIndex(
            equippedWeaponIndex.Value
        );

        Debug.Log(
            $"[{OwnerClientId}] Initial weapon index: {equippedWeaponIndex.Value}"
        );

        if (!IsOwner)
        {
            playerCamera.gameObject.SetActive(false);

            if (cameraController != null)
                cameraController.enabled = false;

            if (playerUI != null)
                playerUI.enabled = false;

            return;
        }

        playerCamera.gameObject.SetActive(true);
    }

    // Awake is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerMovementControler.SetAnimator(animator);
        playerMovementControler.SetPlayer(this);
        playerWeaponsControler.SetAnimator(this);
        playerWeaponsControler.setPlayer(this);
        playerKinimaticsControler.SetPlayer(this);
        playerUI.setPlayer(this);
        OrginalCamera = playerCamera;
        interactable.intitialize(this, playerCamera.transform);

        score.Value = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner)
            return;
        
        playerMovementControler.ReadLocalInput();
        playerMovementControler.Move();
        playerWeaponsControler.Weapon();
        playerKinimaticsControler.UpdateBodyAimr();
        playerKinimaticsControler.AdjustHands();
        



    }

    // Player Getters
    public PlayerHealth GetPlayerHealth()
    {
        return playerHealthControler;
    }
    public PlayerWeapons GetPlayerWeapons()
    {
        return playerWeaponsControler;
    }
    public PlayerMovement GetPlayerMovement()
    {
        return playerMovementControler;
    }
    public Camera GetPlayerCamera()
    {
        return playerCamera;
    }
    public CameraController GetCameraControler()
    {
        return cameraController;
    }
    public PlayerKinimatics GetPlayerKinimatics()
    {
        return playerKinimaticsControler;
    }
    public PlayerAudioManager GetPlayerAudioManager()
    {
        return playerAudioManager;
    }           
    public Animator GetAnimator()
    {
        return animator;
    }
    public NetworkAnimator GetNetworkAnimator()
    {
        return networkAnimator;
    }

    //Player Settors
    public void SetPlayerCamera(Camera newCamera)
    {
        playerCamera = newCamera;
    }

    public override void OnNetworkDespawn()
    {
        equippedWeaponIndex.OnValueChanged -= OnWeaponIndexChanged;
    }


    private void OnWeaponIndexChanged(int previousValue, int newValue)
    {
        Debug.Log(
            $"[{OwnerClientId}] Weapon changed: {previousValue} -> {newValue}"
        );

        playerWeaponsControler.EquipWeaponAtIndex(newValue);
    }


    [Rpc(SendTo.Server)]
    public void RequestWeaponSwitchRpc(RpcParams rpcParams = default)
    {
        // Only accept requests from this player's owner.
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        int nextIndex = playerWeaponsControler.GetNextWeaponIndex(
            equippedWeaponIndex.Value
        );

        if (nextIndex == -1)
            return;

        equippedWeaponIndex.Value = nextIndex;
    }

    public void AddScore(int amount)
    {
        // Only the server can modify score.
        if (!IsServer) return;

        score.Value += amount;

        Debug.Log($"{OwnerClientId} Score: {score.Value}");
    }

    public int GetScore()
    {
        return score.Value;
    }
}
