using UnityEngine;

public class ChaseAttackState : BaseState
{
    private float losePlayerTimer;
    private float hitTimer;
    private float normalSpeed;

    public override void Enter()
    {
        normalSpeed = enemy.Agent.speed; 
        enemy.Agent.speed = enemy.chaseSpeed;
        enemy.Agent.stoppingDistance = 1.1f;
    }

    public override void Exit()
    {
        enemy.Agent.speed = normalSpeed;
        enemy.Agent.stoppingDistance = 0f;
    }

    public override void Perform()
    {
        if (enemy.CanSeePlayer()) //player can be seen
        {
            losePlayerTimer = 0f;
            hitTimer += Time.deltaTime;
            enemy.transform.LookAt(enemy.Player.transform.position); //look at the player

            //run towards the player.
            enemy.Agent.SetDestination(enemy.Player.transform.position);

            float distance = Vector3.Distance(enemy.transform.position, enemy.Player.transform.position);
            if (distance < 1.4f && hitTimer > enemy.fireRate)
            {
                Hit();
            }

            enemy.LastKnowPos = enemy.Player.transform.position; //store the last known position of the player.
        }

        else
        {
            losePlayerTimer += Time.deltaTime;
            if (losePlayerTimer > 5)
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
    }
}