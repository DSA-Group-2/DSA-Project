using UnityEngine;

public class ChaseAttackState : BaseState
{
    private float moveTimer;
    private float losePlayerTimer;
    private float hitTimer;
    private float normalSpeed;

    public override void Enter()
    {
        normalSpeed = enemy.Agent.speed;
        enemy.Agent.speed = enemy.chaseSpeed;
        enemy.Agent.stoppingDistance = 1.7f;
        enemy.Agent.SetDestination(enemy.Player.transform.position);
    }

    public override void Exit()
    {
        enemy.Agent.speed = normalSpeed;
        enemy.Agent.stoppingDistance = 0f;
        enemy.Agent.updateRotation = true;
    }

    public override void Perform()
    {
        if (enemy.CanSeePlayer()) //player can be seen
        {
            //lock the lose player timer and increment the move and shot timers.
            losePlayerTimer = 0f;
            moveTimer += Time.deltaTime;
            hitTimer += Time.deltaTime;
            enemy.Agent.updateRotation = false;
            enemy.transform.LookAt(enemy.Player.transform.position); //look at the player

            //move the enemy to a random position after a random time.
            if (moveTimer > Random.Range(3, 7))
            {
                enemy.Agent.SetDestination(enemy.Player.transform.position);
                moveTimer = 0f;
            }

            float distance = Vector3.Distance(enemy.transform.position, enemy.Player.transform.position);

            //if (distance < 2f && hitTimer > enemy.fireRate)

            if (distance < enemy.attackDistance && hitTimer > enemy.fireRate)
            {
                Hit();
            }

            enemy.LastKnowPos = enemy.Player.transform.position; //store the last known position of the player.
        }

        else
        {
            enemy.Agent.updateRotation = true;
            losePlayerTimer += Time.deltaTime;
            if (losePlayerTimer > 3)
            {
                //Change to search state
                stateMachine.ChangeState(new SearchState());
            }
        }
    }

    public void Hit()
    {
        enemy.Player.GetComponent<PlayerHealth>().TakeDamage(enemy.hitDamage);

        Debug.Log("Hit");
        hitTimer = 0f;
        enemy.GetComponent<EnemyAnimation>().Attack();
    }
}