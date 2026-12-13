using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;


public class NetworkManagerUI : MonoBehaviour
{
    [SerializeField] Canvas StartScreen;

    private void Start()
    {
       
    }

    private void Update()
    {
        
        if (Keyboard.current == null)
        { 
            Debug.LogWarning("Keyboard.current is null. Make sure the Input System package is installed and set up correctly.");
        return;
        }

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            Debug.Log("Starting Host...");
            NetworkManager.Singleton.StartHost();
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            Debug.Log("Starting Client...");
            NetworkManager.Singleton.StartClient();
        }
    }

    public void StartHost()
    {
        Debug.Log("Starting Host...");
        StartScreen.gameObject.SetActive(false);
        NetworkManager.Singleton.StartHost();
    }

    public void StartClient()
    {
        Debug.Log("Starting Client...");
        StartScreen.gameObject.SetActive(false);
        NetworkManager.Singleton.StartClient();
    }
}


