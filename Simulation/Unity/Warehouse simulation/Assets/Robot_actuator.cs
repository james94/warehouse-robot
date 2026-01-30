using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Robot_actuator : MonoBehaviour
{

    float p0 = -0.85f;
    float p1 = -1.15f;

    public GameObject boxesContainer;

    public Transform suctionTransform;

    public Robot robot;

    Warehouse_box picked_box = null;

    // Prevent immediate re-pick after releasing a box.
    [SerializeField] float pickupCooldownSeconds = 0.25f;
    float nextPickupTime = 0f;

    void Awake()
    {
        // Ensure our collider is a trigger; adding a kinematic RB in the inspector is recommended.
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    public void enableActuator()
    {
        transform.localPosition = new Vector3(0, p1, 0);
    }

    public void disableActuator()
    {
        if (picked_box != null)
        {
            // Snapshot and clear our reference first to avoid re-entrancy.
            var box = picked_box;
            picked_box = null;

            // Release physics and parent into the cart.
            box.unpick();
            box.transform.SetParent(boxesContainer.transform, true);
            robot.addBox(box);

            // Small cooldown so actuator does not immediately re-pick the same box while overlapping.
            nextPickupTime = Time.time + pickupCooldownSeconds;
        }

        transform.localPosition = new Vector3(0, p0, 0);
    }

    void OnTriggerEnter(Collider collider)
    {
        if (Time.time < nextPickupTime) return;

        Warehouse_box r = collider.gameObject.GetComponent<Warehouse_box>();
        if (r != null)
        {
            if (!r.picked && picked_box == null)
            {
                picked_box = r;
                r.act = suctionTransform;
                r.picked = true;
            }
        }
    }
}
