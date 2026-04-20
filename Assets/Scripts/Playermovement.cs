using UnityEngine;
public class Playermovement : MonoBehaviour
{
    public Rigidbody rb;
    public float forwardForce = -2000f;
    public float sidewaysForce = 500f;
    private float _timePassed;
    private void FixedUpdate ()
    {
        _timePassed = Time.fixedDeltaTime;
        rb.AddForce(forwardForce * _timePassed, 0, 0);
        if (Input.GetKey("d"))
            rb.AddForce(0, 0, sidewaysForce * _timePassed, ForceMode.VelocityChange);
        if (Input.GetKey("a"))
            rb.AddForce(0, 0, -sidewaysForce * _timePassed, ForceMode.VelocityChange);
        if (rb.position.y < -5)
           FindObjectOfType<GameManager>().Endgame();
	}
}