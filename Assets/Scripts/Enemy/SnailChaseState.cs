using UnityEngine;

public class SnailChaseState: BaseState
    {
        public override void OnEnter(Enemy enemy)
        {
            currentEnemy = enemy;
            currentEnemy.currentSpeed = currentEnemy.chaseSpeed;
            currentEnemy._animator.SetBool("hurt",true);
            currentEnemy._character.invulnerable = true;
            currentEnemy._character.isSnail = true;
        }

        public override void LogicUpdate()
        {
            if (currentEnemy.lostTimeCounter <= 0)
            {
                currentEnemy.SwitchState(NPCState.Patrol);
            }

            if (!currentEnemy._physicsCheck.isGround ||
                (currentEnemy._physicsCheck.touchRightWall && currentEnemy.faceDir.x > 0) ||
                (currentEnemy._physicsCheck.touchLeftWall && currentEnemy.faceDir.x < 0))
            {
                currentEnemy._transform.localScale = new Vector3(currentEnemy.faceDir.x, 1, 1);
            }
        }

        public override void PhysicsUpdate()
        {
            
        }

        public override void OnExit()
        {
            currentEnemy._animator.SetBool("hurt",false);
            currentEnemy._character.invulnerable = false;
            currentEnemy._character.isSnail = false;
        }
    }
