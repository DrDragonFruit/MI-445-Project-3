using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public void InstantiateSFX(Transform transform, GameObject prefab) 
    {
        Instantiate(prefab, transform);
    }

}
