using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Wine : Projectile
{
    protected override void Move()
    {
        Flip();
        base.Move();
    }

    void Flip()
    {
        rb.angularVelocity = transform.right * 30;
    }
}
