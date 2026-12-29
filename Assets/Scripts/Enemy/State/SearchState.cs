using UnityEngine;

public class SearchState : BaseState
{
    private float searchTimer;
    private float moveTimer;

    public override void Enter()
    {
       enemy.Agent.SetDestination(enemy.LastKnowPos); //set the destination of the enemy to the last known position of the player.
    }

    public override void Perform()
    {
        if(enemy.CanSeePlayer())
        {
            stateMachine.ChangeState(enemy.CreateAttackState());
            return;
        }


        //if (enemy.Agent.remainingDistance < enemy.Agent.stoppingDistance)
        if (enemy.Agent.remainingDistance < 0.2f)
        {
            searchTimer += Time.deltaTime;
            moveTimer += Time.deltaTime;

            if (moveTimer > Random.Range(3, 5))
            {
                enemy.Agent.SetDestination(enemy.transform.position + (Random.insideUnitSphere * 10));
                moveTimer = 0f;
            }

            if (searchTimer > 10)
            {
                stateMachine.ChangeState(new PatrolState());
            }
        }

    }

    public override void Exit()
    {

    }

}
