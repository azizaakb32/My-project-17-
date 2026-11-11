using System;
using code.Scripts;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField]
    private Transform path;
    [Header("References")]
   [SerializeField] private Rigidbody2D rb; 
   [Header("Attributes")]
   [SerializeField] private float moveSpeed = 2f;
   
   private Transform _target;
   private int _pathIndex = 0;

   private float baseSpeed;

   private void Start()
   {
       baseSpeed = moveSpeed;
      _target = LevelManeger.main.path[_pathIndex];
   }

   private void Update()
   {
       if (Vector2.Distance(_target.position, transform.position) <= 0.1f)
       {
           _pathIndex++;

           if (_pathIndex == LevelManeger.main.path.Length)
           {
               EnemySpawner.OnEnemyDestroy.Invoke();
               Destroy(gameObject);
               return;
           }
           else
           {
               _target = LevelManeger.main.path[_pathIndex];
           }
       }
   }

  
   private void FixedUpdate()
   {
       Vector2 direction = (_target.position - transform.position).normalized;
       rb.linearVelocity = direction * moveSpeed;
   }

   public void UpdateSpeed(float newSpeed)
   {
       moveSpeed = newSpeed;
   }

   public void ResetSpeed()
   {
       moveSpeed = baseSpeed;
   }
}
