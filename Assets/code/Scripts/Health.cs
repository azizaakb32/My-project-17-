using UnityEngine;

namespace code.Scripts
{
   public class Health : MonoBehaviour
   {
      [Header("Attributes")]
      [SerializeField] private int hitPoints = 2;

      [SerializeField] private int currencyWorth = 50;
      
      private bool _isDestroyed = false;

      public void TakeDamage(int dmg)
      {
         hitPoints -= dmg;

         if (hitPoints <= 0 && !_isDestroyed)
         {
            EnemySpawner.OnEnemyDestroy.Invoke();
            LevelManeger.main.IncreaseCurrency(currencyWorth);
            _isDestroyed = true;
            Destroy(gameObject);
         }
      }
   }
}
