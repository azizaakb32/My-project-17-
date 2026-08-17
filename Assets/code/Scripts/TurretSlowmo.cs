using System.Collections;
using UnityEngine;
using UnityEditor;

namespace code.Scripts
{
    public class TurretSlowmo : MonoBehaviour
    {

        [Header("References")] 
        [SerializeField] private LayerMask enemyMask;
    
        [Header("Attribute")]
        [SerializeField] private float targetingRange = 5f;
        [SerializeField] private float aps = 2f;
        [SerializeField] private float freezeTime = 2f;

        private float _timeUntilFire;
        private void Update()
        {

            _timeUntilFire += Time.deltaTime;
         
            if (_timeUntilFire >= 1f / aps)
            {
                Debug.Log("Freeze");
                FreezeEnemies();
                _timeUntilFire = 0f; 
            
            }
        
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private void FreezeEnemies()
        {
            RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetingRange, (Vector2) transform.position, 0f, enemyMask);

            if (hits.Length > 0)
            {
                for (int i = 0; i < hits.Length; i++)
                {
                    RaycastHit2D hit = hits[i];
                    EnemyMovement em = hit.transform.GetComponent<EnemyMovement>();
                    em.UpdateSpeed(0.5f);

                    StartCoroutine(ResetEnemySpeed(em));
                }
            }
        }

        private IEnumerator ResetEnemySpeed(EnemyMovement em)
        {
            yield return new WaitForSeconds(freezeTime);

            em.ResetSpeed();
        }
        
        private void OnDrawGizmosSelected()
        {
            Handles.color = Color.yellow;
            Handles.DrawWireDisc(transform.position, transform.forward, targetingRange);
        }
    }
}