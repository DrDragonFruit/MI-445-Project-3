using UnityEditor;
using UnityEngine;

public class SlowTile : MonoBehaviour
{
    public GameObject player;
    //sound stuff
    [SerializeField] GameObject sound;
    [SerializeField] Transform transform;
    [SerializeField] SFXManager sfxmanager;

    void Start() 
    {
        sfxmanager = GameObject.Find("LevelAudioHandler").GetComponent<SFXManager>();
    }
    //sound stuff

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == player)
        {
            player.GetComponent<PlayerMovement>().Slow();
            //sound stuff 2
            sfxmanager.InstantiateSFX(transform, sound);
            //sound stuff 2
        }
    }
}
