using System.Collections.Generic;
using UnityEngine;

public class TowerRadius : MonoBehaviour
{

    public GameObject bullet;
    public GameObject currentTarget;
    public List<GameObject> targets = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.GetComponent<EnemyMove>() == null)
            return;

        Debug.Log("Enemy has entered range!");
        targets.Add(col.gameObject);
    }
}
