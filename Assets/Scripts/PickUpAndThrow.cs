using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpAndThrow : MonoBehaviour
{
    public Transform hand;
    public float throwForce = 6f;

    private Rigidbody rbb;
    private FixedJoint joint;
    private bool isHeld = false;

    private void Start()
    {
        rbb = GetComponent<Rigidbody>();
    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.E) && !isHeld)
        {
            PickUp();
        }

        if (Input.GetKeyDown(KeyCode.T) && isHeld)
        {
            ThrowObject();
        }
    }
    private void PickUp()
    {
        isHeld = true;

        transform.position = hand.position;
        transform.rotation = hand.rotation;

        joint = gameObject.AddComponent<FixedJoint>();
        joint.connectedBody = hand.GetComponent<Rigidbody>();

        rbb.useGravity = false;
    }

    private void ThrowObject()
    {
        isHeld = false;

        if (joint != null)
            Destroy(joint);

        rbb.useGravity = true;

        rbb.AddForce(hand.forward * throwForce, ForceMode.Impulse);
    }
}