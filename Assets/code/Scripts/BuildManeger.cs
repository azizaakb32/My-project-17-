using UnityEngine;

namespace code.Scripts
{
    public class BuildManeger : MonoBehaviour
    {
        public static BuildManeger Main;

        [Header("References")]
        //[SerializeField] private GameObject[]  towerPrefabs;
        [SerializeField] private Tower[] towers;
        private  int selectedTower = 0;
        private void Awake()
        {
            Main = this;
        }

        public Tower GetSelectedTower()
        {
            return towers[selectedTower];
        }

        public void SetSelectedTower(int _selectedTower)
        {
            selectedTower = _selectedTower;
        }
    }
}
