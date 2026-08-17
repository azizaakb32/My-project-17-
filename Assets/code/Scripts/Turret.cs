using UnityEditor;
using UnityEngine;

namespace code.Scripts
{
   public class Turret : MonoBehaviour
   {
      [Header("References")]
      [SerializeField] private Transform turretRotationPoint;
      [SerializeField] private LayerMask enemyMask;
      [SerializeField] private Bullet bulletPrefab;
      [SerializeField] private Transform firingPoint;
   
      [Header("Attribute")]
      [SerializeField] private float targetingRange = 5f;
      [SerializeField] private float rotationSpeed = 5f;
      [SerializeField] private float bulletPerSecond = 1f;

      private Transform _target;
      private float _timeUntilFire;

      private void Update()
      {
         if (_target == null)
         {
            FindTarget();
            return;
         }
    

         RotateTowardsTarget();

         if (!CheckTargetIsInRange())
         {
            _target = null;
         }
         else
         {
            _timeUntilFire += Time.deltaTime;
         
            if (_timeUntilFire >= 1f / bulletPerSecond) 
            {
               Shoot(_target);
               _timeUntilFire = 0f; 
            
            }
         }
      }

      // ReSharper disable Unity.PerformanceAnalysis
      private void Shoot(Transform target)
      {
         Bullet bulletObj = Instantiate(bulletPrefab, firingPoint.position, Quaternion.identity);
         bulletObj.SetTarget(target);
      }
      private void FindTarget()
      {
         RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetingRange, (Vector2) transform.position, 0f, enemyMask);

         if (hits.Length > 0)
         {
            _target = hits[0].transform;
         }
      }

      private bool CheckTargetIsInRange()
      {
         return Vector2.Distance(_target.position, transform.position) <= targetingRange;
      }
      private void RotateTowardsTarget()
      {
         float angle = Mathf.Atan2(_target.position.y - transform.position.y, _target.position.x - transform.position.x) * Mathf.Rad2Deg - 90f;
      
         Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
         turretRotationPoint.rotation = Quaternion.RotateTowards(turretRotationPoint.rotation, targetRotation, rotationSpeed * Time.deltaTime);
      }

      private void OnDrawGizmosSelected()
      {
         Handles.color = Color.yellow;
         Handles.DrawWireDisc(transform.position, transform.forward, targetingRange);
      }
   }
}
