using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spikespawner : MonoBehaviour
{

    [SerializeField] Transform spikespawn_from_below;
    [SerializeField] Transform spikespawn_from_above;
    [SerializeField] GameObject spikeuppref;
    [SerializeField] GameObject spikedownpref;
    [SerializeField] float spikespawnspeed =1;
    [SerializeField] float secondspikedelay = 0.3f;


    public void Start()
    {
        StartCoroutine(Spikespawner());
    }


    public IEnumerator Spikespawner()
    {
        yield return new WaitForSeconds(spikespawnspeed);

        Instantiate(spikeuppref, spikespawn_from_below.position + new Vector3(0,1.1f,0), Quaternion.identity);

        yield return new WaitForSeconds(secondspikedelay);

        Instantiate(spikedownpref, spikespawn_from_above.position + new Vector3(0, -1.1f, 0), Quaternion.identity);

        FindAnyObjectByType<camerasidescroll>().sidescrollspeed *= 1.01f;
        FindAnyObjectByType<Plane>().planespeed *= 1.01f;

        StartCoroutine(Spikespawner());

    }



}
