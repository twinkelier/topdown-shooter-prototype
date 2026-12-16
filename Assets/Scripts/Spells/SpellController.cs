using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spells
{
    public class SpellController : MonoBehaviour
    {
        [SerializeField] private List<Projectiles.Projectile> allSpells;
        private int currentSpellIndex = 0;
        private float nextCastTime = 0f;
        [Header("Mana")]
        [SerializeField] private ProgressBar manaBar;
        [SerializeField] private int maxMana;
        [SerializeField] private int manaRecovery;
        [field: SerializeField] private float currentMana;
        public float CurrentMana
        {
            get => currentMana;
            set
            {
                currentMana = value;
                Helper.Actions.OnManaChanged?.Invoke(currentMana / maxMana);
            }
        }

        private void Awake()
        {
            CurrentMana = maxMana;
            Helper.Actions.OnManaChanged += manaBar.SetSize;
        }

        private void Update()
        {
            if (Input.GetMouseButton(0))
            {
                CastSpells();
            }
            else if (Input.GetMouseButtonUp(0))
            {
                currentSpellIndex = 0; // reset index when mouse is released.
                nextCastTime = 0;
            }

            RecoverMana();
        }

        private void CastSpells()
        {
            if (currentSpellIndex < allSpells.Count)
            {
                if (Time.time > nextCastTime)
                {
                    var _spell = allSpells[currentSpellIndex];
                    currentSpellIndex++;
                    if (_spell.SpellData.ManaDrain > CurrentMana) return; // not enough mana to cast spell.

                    var _projectile = Instantiate(_spell, transform.position, transform.rotation);
                    CurrentMana = _projectile.Cast(CurrentMana); // see if u can change this to a ref in the future...
                    nextCastTime = _projectile.CastDelay + Time.time;
                }
            }
            else
            {
                currentSpellIndex = 0; // loops back to the first spell.
            }
        }

#if UNITY_EDITOR
        private void OnGUI()
        {
            // editor only showing current mana in screen.
            GUI.skin.label.fontSize = 72;
            GUI.color = Color.blue;
            GUILayout.Label(CurrentMana.ToString());
        }
#endif

        private void RecoverMana()
        {
            if (CurrentMana < maxMana)
            {
                CurrentMana += manaRecovery * Time.deltaTime;
                return;
            }

            CurrentMana = maxMana;
        }
    }
}
