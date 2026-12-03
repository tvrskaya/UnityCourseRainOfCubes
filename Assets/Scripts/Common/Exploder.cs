using System.Collections.Generic;
using UnityEngine;

public static class Exploder
{
    public static void Explode(Vector3 position, float radius, LayerMask layerMask, float force, Rigidbody sourceBody)
    {
        Collider[] colliders = Physics.OverlapSphere(
            position,
            radius,
            layerMask,
            QueryTriggerInteraction.Ignore);

        HashSet<Rigidbody> affectedBodies = new HashSet<Rigidbody>();

        foreach (Collider collider in colliders)
        {
            Rigidbody body = collider.attachedRigidbody;

            if (body == null || body.isKinematic || body == sourceBody || !affectedBodies.Add(body))
            {
                continue;
            }

            body.AddExplosionForce(force, position, radius, 0f, ForceMode.Impulse);
        }
    }
}
