using UnityEngine;

public class Door : MonoBehaviour, InteractInterface
{
    public int cost = 0;
    public bool isNodeGenerator = false;
    public Transform nodeSpawnPOS;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(Player player)
    {
        Debug.Log("Door is opening");
        if(GameManager.gameInstance.GetScore() >= cost)
        {
           GameManager.gameInstance.AddScore(-cost);
            if(isNodeGenerator)
            {
                GenerateNode();
            }
            Debug.Log("Door opened");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Not enough money to open the door");
        }
    }
    public void Interact2(Player player)
    {
        // This method can be used for a secondary interaction if needed
        Debug.Log("Secondary interaction with the door");
    }
    void GenerateNode()
    {
        if(GameManager.gameInstance.NodesList != null)
        {
            Instantiate(GameManager.gameInstance.NodesList[Random.Range(0, GameManager.gameInstance.NodesList.Count)], nodeSpawnPOS.position, nodeSpawnPOS.rotation);
            Debug.Log("Generating node...");
            // Implement node generation logic here
            if(GameManager.gameInstance.navMeshSurface != null)
            {
                GameManager.gameInstance.navMeshSurface.BuildNavMesh();
                Debug.Log("NavMesh rebuilt after node generation.");
            }
            else
            {
                Debug.LogWarning("NavMeshSurface is not assigned in GameManager.");
            }
        }



    }
}
