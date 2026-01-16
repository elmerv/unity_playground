using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class buoyancyObject : MonoBehaviour
{
    public Transform[] floaters;

    public float underWaterDrag = 3;

    public float underWaterAngularDrag = 1;

    public float airDrag = 3;

    public float airAngularDrag = 1;

    public float floatingPower = 15f;

    public float waterHeight = 0f;

    Rigidbody m_RigidBody;

    bool underwater;

    int floatersUnderwater;

    // Start is called before the first frame update
    void Start()
    {
        m_RigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    // changed from update() to FixedUpdate() since this is all physics.
    void FixedUpdate()
    {
        floatersUnderwater = 0;
        for (int i = 0; i < floaters.Length; i++)
        {
            float difference = floaters[i].position.y - waterHeight;
            if (difference < 0)
            {
                // the lower the object is from the surface of the water, the greater force that launches it up
                m_RigidBody.AddForceAtPosition(Vector3.up * floatingPower * Mathf.Abs(difference), floaters[i].position, ForceMode.Force);
                floatersUnderwater += 1;
                if (!underwater)
                {
                    underwater = true;
                    SwitchState(underwater);
                }
            }
        }

        
        if (underwater && floatersUnderwater == 0)
        {
            underwater = false;
            SwitchState(underwater);
        }
    }

    void SwitchState(bool isUnderWater)
    {
        if (isUnderWater)
        {
            m_RigidBody.drag = underWaterDrag;
            m_RigidBody.angularDrag = underWaterAngularDrag;
        }
        else
        {
            m_RigidBody.drag = airDrag;
            m_RigidBody.angularDrag = airAngularDrag;
        }
    }
}

