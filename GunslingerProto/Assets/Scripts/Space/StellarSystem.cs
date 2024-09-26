using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StellarSystem : MonoBehaviour
{
   [SerializeField] private List<Planet> m_Planets = new List<Planet>();
   [SerializeField] private Planet m_PlanetPrefab;
   [SerializeField] private SystemBounds m_SystemBounds;

   private void Awake()
   {
      foreach (var planet in m_Planets)
      {
         planet.OnEnterSpace += ()=>{PauseOrbits(false);};
         planet.OnEnterAtmosphere += ()=>{PauseOrbits(true);};
      }
   }

   private void PauseOrbits(bool inPause)
   {
      foreach (var planet in m_Planets)
      {
         planet.orbit.PauseOrbit(inPause);
         foreach (var satelite in planet.satelites)
         {
            satelite.orbit.PauseOrbit(inPause);
         }
      }
      m_SystemBounds.DisableUI(inPause);
   }
}
