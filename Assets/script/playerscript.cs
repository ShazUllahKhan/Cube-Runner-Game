using UnityEngine;

public class playerscript : MonoBehaviour
{
    public float forwardforce = 1000f;
    public float sidewayforce=10f;
    public Rigidbody rigidbody;
    public float maxX;
    public float minX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 playerpos = transform.position;
        /* if (playerpos.x < minX)
         {
             playerpos.x = minX;
         }transform.position = playerpos;
         if (playerpos.x > maxX)
         {
             playerpos.x = maxX;
         }transform.position = playerpos;*/
        playerpos.x = Mathf.Clamp(playerpos.x, minX, maxX);
        transform.position = playerpos;
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.position = transform.position + new Vector3(sidewayforce * Time.deltaTime, 0, 0);
            rigidbody.AddForce(10f * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position = transform.position + new Vector3(-sidewayforce * Time.deltaTime, 0, 0);
            // rigidbody.AddForce(-10f * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.position = transform.position + new Vector3(sidewayforce * Time.deltaTime, 0, 0);
            // rigidbody.AddForce(10f * Time.deltaTime, 0, 0);
        } 
        if (Input.GetKey(KeyCode.A))
        {
            transform.position = transform.position + new Vector3(-sidewayforce * Time.deltaTime, 0, 0);
             rigidbody.AddForce(-10f * Time.deltaTime, 0, 0);
        }

    }
    private void FixedUpdate()
    {
       rigidbody.AddForce(0, 0, forwardforce * Time.deltaTime);
    }
}
