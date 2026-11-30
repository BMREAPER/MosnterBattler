using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class IkeaShelf : MonoBehaviour
{
    public List<GameObject> shelfItems = new List<GameObject>();
    public List<Transform> shelfPositions = new List<Transform>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    
    void Start()
    {
        SpawnObeject();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnObeject()
    {
        int randomIndex = Random.Range(0, shelfItems.Count );

        for (int i = 0; i < shelfPositions.Count; i++)
        {
            if(randomIndex <= shelfItems.Count)
            {
                GameObject item = Instantiate(shelfItems[randomIndex], shelfPositions[i].position, shelfPositions[i].rotation);
                item.transform.parent = this.transform;
            }

            else 
            {
                Debug.Log("No item spawned");
                continue;
            }
        }

    }


}
