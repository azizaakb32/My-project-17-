using UnityEngine;

namespace code.Scripts
{
   public class Plot : MonoBehaviour
   {
      [Header("References")] 
      [SerializeField] private SpriteRenderer sr;
      [SerializeField] private Color hoverColor;
   
      private GameObject _tower;
      private Color _startColor;

      private void Start()
      {
         _startColor = sr.color;
      }

      private void OnMouseEnter()
      {
         sr.color = hoverColor;
      }

      private void OnMouseExit()
      {
         sr.color = _startColor;
      }

      private void OnMouseDown()
      {
         if (_tower != null) return;

         Tower towerToBuild = BuildManeger.Main.GetSelectedTower();

         if (towerToBuild.cost > LevelManeger.main.currency)
         {
            Debug.Log("You can't effort this tower.");
            return;
         }
         LevelManeger.main.SpendCurrency(towerToBuild.cost);
         _tower = Instantiate(towerToBuild.prefab, transform.position, Quaternion.identity);
      }
   }
}
