using UnityEngine;
using System.Collections;

public class MouseLook: MonoBehaviour{

    public enum RotationAxes{
        MouseXandY = 0,
        MouseX =1,
        MouseY =2
    }
    public RotationAxes axes = RotationAxes.MouseXandY;
    public float sensytiveHor = 9.0f;
    public float sensytiveVer = 9.0f;
    public float minVer = -45.0f;
    public float maxVer =45.0f;
    private float _rotationX =0;

    void Start(){
        Rigidbody body = GetComponent<Rigidbody>();
        if (body !=null) body.freezeRotation = true;
    }

    void Update(){
        if (axes == RotationAxes.MouseX){
            transform.Rotate(0,sensytiveHor*Input.GetAxis("Mouse X"),0);
            Debug.Log("xxxx");
        }
        else if (axes==RotationAxes.MouseY){
            _rotationX -= Input.GetAxis("Mouse Y")*sensytiveVer;
            _rotationX = Mathf.Clamp(_rotationX, minVer, maxVer);
            float rotationY = transform.localEulerAngles.y;
            transform.localEulerAngles = new Vector3(_rotationX, rotationY,0);

            Debug.LogFormat("rotaY = {0}  rotaX={1}",rotationY, _rotationX);
        }
        else{
            _rotationX -= Input.GetAxis("Mouse Y")* sensytiveVer;
            _rotationX = Mathf.Clamp(_rotationX,minVer,maxVer);
            float rotationY = transform.localEulerAngles.y + Input.GetAxis("Mouse X")*sensytiveHor;
            transform.localEulerAngles = new Vector3(_rotationX,rotationY, 0);


        }
    }
}