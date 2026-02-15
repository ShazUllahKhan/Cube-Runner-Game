using UnityEngine;

public class PlayerCollision : MonoBehaviour
{public playerscript PlayerScript;
public Score score;
public gameController Gamecontroller;
public AudioSource audiosource;
public AudioSource audio;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Collectible")
        {score.AddScore(1);
            Destroy(other.gameObject);
            audiosource.Play();
        }
        
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Obstacle")
        {
             Gamecontroller.GameOver();
            PlayerScript.enabled=false;
            audio.Play();
           
        }
    }
}
