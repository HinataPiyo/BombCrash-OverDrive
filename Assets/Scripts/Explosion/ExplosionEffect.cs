using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    List<ParticleSystem> particles = new List<ParticleSystem>();

    void Awake()
    {
        particles = GetComponentsInChildren<ParticleSystem>().ToList();
    }

    void Update()
    {
        particles.RemoveAll(particle => particle.isStopped);

        if(particles.Count == 0) Destroy(gameObject);
    }
}