 public abstract class BaseState
 {
     protected Enemy currentEnemy;
     /// <summary>
     /// 进入状态
     /// </summary>
     public abstract void OnEnter(Enemy enemy);
     /// <summary>
     /// 逻辑更新
     /// </summary>
     public abstract void LogicUpdate();
     /// <summary>
     /// 物理跟新
     /// </summary>
     public abstract void PhysicsUpdate();
     /// <summary>
     /// 退出
     /// </summary>
     public abstract void OnExit();
 }
