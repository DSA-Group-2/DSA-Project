using System.Globalization;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;


public enum EnemyType
{
    Robot,
    Zombie,
    Ghost,

}

public class Enemy : MonoBehaviour
{
    private StateMachine stateMachine;
    private NavMeshAgent agent;
    private GameObject player;

    private Vector3 lastKnowPos;

    public NavMeshAgent Agent { get => agent; }
    public GameObject Player { get => player; }

    public Vector3 LastKnowPos { get => lastKnowPos; set => lastKnowPos = value; }

    public Path path;
    //public GameObject debugsphere;

    [Header("Type")]
    public EnemyType type;

    [Header("Ataque de cerca (zombie)")]
    public float chaseSpeed = 5.5f; //velocidad del zombie cuando persigue al jugador
    public float hitDamage = 15f;   //daño que hace el zombie al jugador

    [Header("Lanzar cosas (fantasma)")]
    public float throwSpeed = 12f;      //velocidad del objeto lanzado

    public float attackDistance = 2f; //Distancia a la que el enemigo puede atacar al jugador

    public BaseState CreateAttackState()
    {
        if (type == EnemyType.Robot)
        {
            return new AttackState();
        }

        else if (type == EnemyType.Zombie)
        {
            return new ChaseAttackState();
        }
        else if (type == EnemyType.Ghost)
        {
            return new ThrowAttackState();
        }
        else
        {
            return null;
        }

    }



    [Header("Health")]
    public float health;


    [Header("Sight Values")]
    public float sightDistance = 20f;
    public float fieldofView = 85f;

    //Para que el rayo salga desde los ojos del enemigo y no desde el suelo.
    public float eyeHeight;

    [Header("Weapon Values")]

    public Transform gunBarrel;
    [Range(0.1f, 10f)]
    public float fireRate;
    //Just for debugging
    [SerializeField]

    private string currentState;







    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = GetComponent<StateMachine>();
        agent = GetComponent<NavMeshAgent>();

        stateMachine.Initialise();

        player = GameObject.FindGameObjectWithTag("Player");


    }

    // Update is called once per frame
    void Update()
    {
        CanSeePlayer();
        currentState = stateMachine.activeState.ToString();
        //if (debugsphere != null) debugsphere.transform.position = lastKnowPos;

    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        Vector3 target = player.transform.position;
        target.y = transform.position.y;
        transform.LookAt(target);

        EnemyHealthBar bar = GetComponentInChildren<EnemyHealthBar>();

        if (bar != null)
        {
            bar.TakeDamage();
        }

        if (health <= 0)
        {
            onDeath();
        }

    }

    public void onDeath()
    {
        if (type == EnemyType.Zombie)
        {
            GetComponent<EnemyAnimation>().Die();   //Cae y luego desaparece
        }
        else
        {
            Destroy(gameObject);                    //Destrruye el enemigo sin animación
        }
    }


    public bool CanSeePlayer()
    {
        if (player != null)
        {
            //is the player close enough to be seen?
            if (Vector3.Distance(transform.position, player.transform.position) < sightDistance)
            {
                Vector3 targetDirection = player.transform.position - transform.position - (Vector3.up * eyeHeight);
                float angleToPlayer = Vector3.Angle(targetDirection, transform.forward);    

                //target directions corresponds to the player.

                if (angleToPlayer >= -fieldofView && angleToPlayer <= fieldofView)
                {
                    //Ray ray = new Ray(transform.position + (Vector3.up * eyeHeight), targetDirection);
                    //Ray ray = new Ray(transform.position + (Vector3.up * eyeHeight) + (transform.forward * 0.55f), targetDirection);
                    Vector3 eyes = transform.position + (Vector3.up * eyeHeight) + (transform.forward * 0.4f);
                    Ray ray = new Ray(eyes, player.transform.position - eyes);

                    RaycastHit hitInfo = new RaycastHit();
                    if(Physics.Raycast(ray, out hitInfo, sightDistance))
                    {
                        if(hitInfo.transform.gameObject == player)
                        {
                            Debug.DrawRay(ray.origin, ray.direction * sightDistance);

                            return true;
                        }
                    }
                }
            }
        }
            
        return false;

    }
}
