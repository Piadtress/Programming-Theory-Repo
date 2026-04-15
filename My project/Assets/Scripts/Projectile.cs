using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    protected Rigidbody rb;
    [Min(0f)]
    [SerializeField]
    private float _moveSpeed;
    public float MoveSpeed;
    {
        get => _moveSpeed;
        protected set => _moveSpeed = Mathf.Max(0, value);
    }
    Vector3 facing;
    private int xAxisBound = 10;
    private int zAxisBound = -6;

    private void Start()
    {
        facing = transform.forward;
        Move();
    }
    private void Update()
    {
        DestroyOutOfBounds();
    }
    protected virtual void Move()
    {
        rb.linearVelocity = facing * MoveSpeed;
    }
    void DestroyOutOfBounds()
    {
        if (transform.position.x > xAxisBound || transform.position.z < zAxisBound)
        {
            Destroy(gameObject);
        }
    }
}
