using UnityEngine;

public class ThrowAttackState : BaseState
{
    private float moveTimer;
    private float losePlayerTimer;
    private float throwTimer;

    public override void Enter()
    {
    }

    public override void Exit()
    {
    }

    public override void Perform()
    {
        if (enemy.CanSeePlayer()) //player can be seen
        {
            losePlayerTimer = 0f;
            moveTimer += Time.deltaTime;
            throwTimer += Time.deltaTime;
            enemy.transform.LookAt(enemy.Player.transform.position); //look at the player

            //move the enemy to a random position after a random time.
            if (moveTimer > Random.Range(3, 7))
            {
                enemy.Agent.SetDestination(enemy.transform.position + (Random.insideUnitSphere * 5));
                moveTimer = 0f;
            }

            if (throwTimer > enemy.fireRate)
            {
                Throw();
            }

            enemy.LastKnowPos = enemy.Player.transform.position; //store the last known position of the player.
        }

        else
        {
            losePlayerTimer += Time.deltaTime;
            if (losePlayerTimer > 4)
            {
                //Change to search state
                stateMachine.ChangeState(new SearchState());
            }
        }
    }

    public void Throw()
    {
        Transform throwPoint = enemy.gunBarrel;

        //instantiate the object to throw.
        GameObject thrown = GameObject.Instantiate(Resources.Load("Prefabs/ThrowableObject") as GameObject, throwPoint.position, enemy.transform.rotation);
        //calculate the direction to the player
        Vector3 throwDirection = (enemy.Player.transform.position - throwPoint.position).normalized;
        //add speed to the rigidbody
        thrown.GetComponent<Rigidbody>().linearVelocity = throwDirection * enemy.throwSpeed;

        Debug.Log("Throw");
        throwTimer = 0f;
        enemy.GetComponent<EnemyAnimation>().Attack();
    }
}