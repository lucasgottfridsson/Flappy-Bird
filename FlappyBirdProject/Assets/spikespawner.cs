using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class spikespawner : MonoBehaviour
{

    [SerializeField] Transform spikespawn_from_below;
    [SerializeField] Transform spikespawn_from_above;
    [SerializeField] GameObject spikeuppref;
    [SerializeField] GameObject grassySpikeUp;
    [SerializeField] GameObject spikedownpref;
    [SerializeField] float spikespawnspeed =2;
    [SerializeField] float secondspikedelay = 0.25f;
    [SerializeField] public TextMeshProUGUI Score_text;
    [SerializeField] float scenerySpawnSpeed = 1.5f;
    [SerializeField] GameObject scenerypref;
    [SerializeField] Transform scenerySpawner;
    public int score;


    public void Start()
    {
        StartCoroutine(Spikespawner());
        StartCoroutine(ScenerySpawner());
    }

  
    public IEnumerator Spikespawner()
    {
        if (FindAnyObjectByType<camerasidescroll>().sidescrollspeed > 0)
        {
            
            
            yield return new WaitForSeconds(spikespawnspeed);
          
            Instantiate(spikeuppref, spikespawn_from_below.position + new Vector3(0, 1.1f, 0), Quaternion.identity);

            yield return new WaitForSeconds(secondspikedelay);

            Instantiate(spikedownpref, spikespawn_from_above.position + new Vector3(0, -1.1f, 0), Quaternion.identity);

            FindAnyObjectByType<camerasidescroll>().sidescrollspeed *= 1.01f;
            FindAnyObjectByType<Plane>().planespeed *= 1.01f;
            spikespawnspeed *= 0.99f;
            if (spikespawnspeed <= 0.4)
            {
                spikespawnspeed = 0.4f;
            }

           if(score >= 5)
            {
                spikeuppref = grassySpikeUp;
            }



        }


        StartCoroutine(Spikespawner());

    }


   
    public IEnumerator ScenerySpawner()
    {
        yield return new WaitForSeconds(scenerySpawnSpeed);

        Instantiate(scenerypref, scenerySpawner.position + new Vector3(5.332708f, 0,0), scenerySpawner.rotation);

        StartCoroutine(ScenerySpawner());
            

    }




}
