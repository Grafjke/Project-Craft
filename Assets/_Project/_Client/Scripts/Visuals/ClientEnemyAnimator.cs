using ProjectCraft._Server;
using ProjectCraft._Shared;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectCraft._Client
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(ServerEnemyEntity))]
    [RequireComponent(typeof(ServerEnemyAI))]
    public class ClientEnemyAnimator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;

        private NavMeshAgent _agent;
        private ServerEnemyEntity _entity;
        private ServerEnemyAI _ai;

        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _entity = GetComponent<ServerEnemyEntity>();
            _ai = GetComponent<ServerEnemyAI>();

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }
        }

        private void OnEnable()
        {
            if (_ai != null) _ai.OnEnemyAttack += HandleAttack;
            if (_entity != null)
            {
                _entity.OnDamageTaken += HandleDamageTaken;
                _entity.OnEnemyDied += HandleDeath;
            }
        }

        private void OnDisable()
        {
            if (_ai != null) _ai.OnEnemyAttack -= HandleAttack;
            if (_entity != null)
            {
                _entity.OnDamageTaken -= HandleDamageTaken;
                _entity.OnEnemyDied -= HandleDeath;
            }
        }

        private void Update()
        {
            if (animator == null || _entity.IsDead) return;

            bool isMoving = _agent != null && _agent.enabled && _agent.isOnNavMesh &&
                            (_agent.pathPending ||
                             _agent.remainingDistance > _agent.stoppingDistance + 0.05f ||
                             _agent.velocity.sqrMagnitude > 0.01f);

            animator.SetBool(IsMovingHash, isMoving);
        }

        private void HandleAttack()
        {
            if (animator != null && !_entity.IsDead)
            {
                animator.SetTrigger(AttackHash);
            }
        }

        private void HandleDamageTaken(IDamageable attacker)
        {
            if (animator != null && !_entity.IsDead)
            {
                animator.SetTrigger(HitHash);
            }
        }

        private void HandleDeath()
        {
            if (animator != null)
            {
                animator.SetBool(IsMovingHash, false);
                animator.SetBool(IsDeadHash, true);
            }
        }
    }
}
