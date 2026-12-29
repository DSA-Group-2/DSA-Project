using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    public Animator animator;
    public string moveAnimation = "Walk";
    public string attackAnimation = "Scratch";
    public float attackTime = 1.5f;     //lo que dura la animación de ataque
    public float impactTime = 0.42f;    //segundo de la animación en el que llega el golpe

    private Enemy enemy;
    private string currentAnimation = "";
    private float busyTimer;            //tiempo que le queda al ataque

    void Start()
    {
        enemy = GetComponent<Enemy>();
    }

    void Update()
    {
        //En el caso de que este realizando la tarea de ataque, no se puede cambiar de animación hasta que termine.
        if (busyTimer > 0)
        {
            busyTimer -= Time.deltaTime;
            return;
        }

        if (enemy.Agent.velocity.magnitude > 0.1f)
        {
            Play(moveAnimation, 0f);
        }
        else
        {
            Play("Idle", 0f);
        }
    }

    //Función que es llamada por los estados ChaseAttackState (Hit) y ThrowAttackState (Throw).
    public void Attack()
    {
        float startTime = impactTime - 0.2f;    //Para que empiece con el brazo levantado para poder atacar.
        currentAnimation = "";
        Play(attackAnimation, startTime);
        busyTimer = attackTime - startTime;
    }

    //La llama Enemy (onDeath) para que el zombie muera con animación.
    public void Die()
    {
        //Primer proceso de parar el zombie y sus componentes para que no pueda moverse ni atacar.
        enabled = false;                                    
        enemy.enabled = false;                              
        GetComponent<StateMachine>().enabled = false;       
        enemy.Agent.enabled = false;                        
        GetComponent<CapsuleCollider>().enabled = false;    

        Play("Death", 0f);
        Destroy(gameObject, 2.5f);
    }

    private void Play(string animationName, float startTime)
    {
        if (currentAnimation == animationName) return;  

        currentAnimation = animationName;
        animator.CrossFadeInFixedTime(animationName, 0.1f, 0, startTime);
    }
}