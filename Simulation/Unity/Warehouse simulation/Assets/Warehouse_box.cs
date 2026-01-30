using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Warehouse_box : MonoBehaviour
{
    public bool picked = false;
    public Transform act = null;
    public Rigidbody rig;
    public BoxCollider bc;
    public Transform bshelf;

    IEnumerator disableGravity()
    {
        yield return new WaitForSeconds(2.0f);

        rig.isKinematic = true;
        rig.useGravity = false;
        bc.enabled = false;
    }

    public void enableGravity()
    {
        // Make the box dynamic and let physics take over.
        rig.isKinematic = false;
        rig.useGravity = true;
        bc.enabled = true;

        // Do not re-parent to the shelf on gravity enable; leave parent unchanged.
        // This prevents fighting against intended cart/ramp logic.
        // If needed, the caller (Robot) will decide parenting explicitly.

        // Ensure actuator reference is cleared so no position "follow" happens accidentally.
        act = null;
    }

    public void unpick()
    {
        picked = false;

        // Clear actuator link to stop following in Update.
        act = null;

        rig.isKinematic = false;
        rig.useGravity = true;

        StartCoroutine(disableGravity());
    }

    void Update()
    {
        if (picked && act != null)
        {
            transform.position = act.transform.position;
        }
    }

}
