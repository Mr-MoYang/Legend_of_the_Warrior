 using UnityEngine;

 public class BaseChaseState:BaseState
    {
        public override void OnEnter(Enemy enemy)
        {
            currentEnemy = enemy;
            // Debug.Log("切换了状态");
            currentEnemy.currentSpeed = currentEnemy.chaseSpeed;
            currentEnemy._animator.SetBool("run",true);
        }

        public override void LogicUpdate()
        {
            if (currentEnemy.lostTimeCounter <= 0)
            {
                currentEnemy.SwitchState(NPCState.Patrol);
            }
            if (!currentEnemy._physicsCheck.isGround ||(currentEnemy._physicsCheck.touchRightWall&& currentEnemy.faceDir.x>0) || (currentEnemy._physicsCheck.touchLeftWall&& currentEnemy.faceDir.x<0))
            {
                currentEnemy._transform.localScale = new Vector3(currentEnemy.faceDir.x, 1, 1);
            }
        }

        public override void PhysicsUpdate()
        {
        }

        public override void OnExit()
        {
            // currentEnemy.lostTimeCounter = currentEnemy.lostTime;
            currentEnemy._animator.SetBool("run",false);
        }
    }
