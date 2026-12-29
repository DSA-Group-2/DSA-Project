using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Weapon : MonoBehaviour
{
    public string weaponName;
    public int damage;

    public bool automaticFire;
    public float fireRate;

    public float bulletSpeed;

    public float flance;

    public Transform bulletSpawnLocation;
    public Vector3 hipPostion;
    public Vector3 aimPosition;

    public ParticleSystem muzzleFlash;
    public void StandardFire(Camera cam, PlayerCombat combat)
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit, 100f))
        {
            muzzleFlash.Play();
            TrailRenderer trail = Instantiate(combat.bulletTrail, bulletSpawnLocation.position, Quaternion.identity);
            StartCoroutine(SpawnTrail(trail, hit, hit.normal, combat.hitEffect));
        }

    }

    public IEnumerator SpawnTrail(TrailRenderer trail, RaycastHit hit, Vector3 hitNormal, GameObject hitEffect)
    {
        //Calculate the distance to the hit

        Vector3 startPosition = trail.transform.position;
        float distance = Vector3.Distance(trail.transform.position, hit.point);
        float remainingDistance = distance;


        //Move the trail towards the hit

        while(remainingDistance > 0)
        {
            trail.transform.position = Vector3.Lerp(startPosition, hit.point, 1 - (remainingDistance / distance));
            remainingDistance -= bulletSpeed * Time.deltaTime;
            yield return null;
        }

        // Check to see what we hit 
        trail.transform.position = hit.point;

        if (hit.collider == null)
        {
            Destroy(trail.gameObject);
            yield break;
        }

        if (hit.collider.CompareTag("Enemy"))
        {
            //Enemy enemy = hit.transform.root.GetComponent<Enemy>();
            Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
            enemy.TakeDamage(damage);
            GameObject sparks = Instantiate(hitEffect, hit.point, Quaternion.identity);

            foreach (ParticleSystem particles in sparks.GetComponentsInChildren<ParticleSystem>())
            {
                ParticleSystem.MainModule main = particles.main;
                main.startColor = Color.red;
                main.startSizeMultiplier *= 0.3f;
            }
        }


        else
        {
            Instantiate(hitEffect, hit.point, Quaternion.identity);
        }

        if(hit.rigidbody != null)
        {
            hit.rigidbody.AddForce(-hit.normal * 100);
        }

        Destroy(trail.gameObject, trail.time);
    }

}
