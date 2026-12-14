using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class Player : NetworkBehaviour
{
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
        playerWeaponsControler.SetAnimator(this);
        playerWeaponsControler.setPlayer(this);
        playerKinimaticsControler.SetPlayer(this);
        playerUI.setPlayer(this);
        OrginalCamera = playerCamera;
        interactable.intitialize(this, playerCamera.transform);
       
     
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

    //Player Settors
    public void SetPlayerCamera(Camera newCamera)
    {
        playerCamera = newCamera;
    }
}
