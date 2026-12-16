using UnityEngine;


    public interface Idamage
    {
        // Interface to assign damage to an object
        void takeDamage(float amountOfDamageTaken, ulong attackerClientId);

        float GetHealth();

        void CutSpeed(float duration, float strength);

        void TickDamage(float duration, float amountpertick, float tickrate);
    }


