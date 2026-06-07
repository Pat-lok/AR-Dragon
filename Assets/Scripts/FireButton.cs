using UnityEngine;

public class FireButton : MonoBehaviour
{
    public void Fire()
    {
        if (PrefabCreator.SpawnedDragon != null)
        {
            PrefabCreator.SpawnedDragon
                .GetComponent<DragonFire>()
                .BreatheFire();
        }
    }
}