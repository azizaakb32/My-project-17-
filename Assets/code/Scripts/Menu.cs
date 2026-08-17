using System;
using code.Scripts;
using TMPro;
using UnityEngine;

public class Menu : MonoBehaviour
{
  [Header("References")] 
  [SerializeField] private TextMeshProUGUI currencyUI;

  [SerializeField] private Animator anim;

  private bool isMenuOpen = true;

  public void ToggleMenu()
  {
    isMenuOpen = !isMenuOpen;
    anim.SetBool("MenuOpen", isMenuOpen);
  }
  
  private void OnGUI()
  {
    currencyUI.text = LevelManeger.main.currency.ToString();
  }

  public void SetSelected()
  {
    
  }
}
