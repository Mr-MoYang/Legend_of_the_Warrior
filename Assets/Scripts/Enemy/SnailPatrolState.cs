
    public class SnailPatrolState:BaseState
    {
        public override void OnEnter(Enemy enemy)
        {
            currentEnemy = enemy; 
            currentEnemy.currentSpeed = currentEnemy.normalSpeed;
        }

        public override void LogicUpdate()
        {
            //TODO 发现player切换到chase追击状态

            // if (currentEnemy.FoundPlayer()&& !currentEnemy._character.invulnerable)
            if (currentEnemy.FoundPlayer())
            {
                currentEnemy.SwitchState(NPCState.Chase);
            }
         
            if (!currentEnemy._physicsCheck.isGround ||(currentEnemy._physicsCheck.touchRightWall&& currentEnemy.faceDir.x>0) || (currentEnemy._physicsCheck.touchLeftWall&& currentEnemy.faceDir.x<0))
            {
                currentEnemy.wait = true;
                currentEnemy._animator.SetBool("walk", false);
            }
            else
            {
                currentEnemy._animator.SetBool("walk", true);
            }
        }

        public override void PhysicsUpdate()
        {
            
        }

        public override void OnExit()
        {
            currentEnemy._animator.SetBool("walk",false);
        }
    }