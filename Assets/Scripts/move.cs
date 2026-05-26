using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move : MonoBehaviour
{
    public float speed =1f;
    public Animator animator; 
    private int _state;
    private CharacterController _charController; 
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        _charController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float v = Input.GetAxis("Horizontal")* speed;
        float h = Input.GetAxis("Vertical")*speed;
        _state = (int)h;
        Vector3 movement = new Vector3(v*Time.deltaTime,0,h*Time.deltaTime);
        movement = Vector3.ClampMagnitude(movement, speed);
        movement.y = -9.8f;
        movement = transform.TransformDirection(movement);
        _charController.Move(movement);
        
        animator.SetInteger("state", _state);
        //transform.Translate(v*Time.deltaTime,0,h*Time.deltaTime);
        
    }
}
