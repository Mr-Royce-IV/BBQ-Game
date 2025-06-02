using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class MyEnemy : MonoBehaviour
{

    public Slider healthSlider;

    

    public float distance;
    public Transform Player;
    public UnityEngine.AI.NavMeshAgent enemy;
    public int value;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        distance = Vector3.Distance(this.transform.position, Player.position);
        

        if (distance < 25)
        {
            // too far etc.
            enemy.SetDestination(Player.position);
        }

    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            healthSlider.value -= 1;

        }

        if(collision.gameObject.tag == "Player" && healthSlider.value == 0)
         {
            Destroy(collision.gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

    }

}

