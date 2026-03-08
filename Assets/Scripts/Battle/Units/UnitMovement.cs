using UnityEngine;
using UnityEngine.AI;

namespace ArmyClash.Battle
{
    public struct UnitMovement
    {
        private const float AttackEnterRange = 1.2f;
        private const float AttackExitRange = 1.5f;
        private const float RetargetThreshold = 1f;

        private readonly NavMeshAgent _agent;
        private readonly Transform _transform;
        private readonly float _scale;

        private float _speed;
        private bool _isMoving;
        private Vector3 _lastSetDest;

        private bool IsAttacking { get; set; }

        public UnitMovement(NavMeshAgent agent, Transform transform, float scale)
        {
            _agent = agent;
            _transform = transform;
            _scale = scale;
            _speed = 0f;
            _isMoving = false;
            _lastSetDest = transform.position;
            IsAttacking = false;
        }

        public void Initialize(float speed)
        {
            _speed = speed;
            _agent.radius = _scale * 0.5f;
            _agent.height = _scale;
            _agent.autoBraking = false;
            _agent.stoppingDistance = 0f;
            _agent.speed = 0f;
            _agent.velocity = Vector3.zero;
            _agent.avoidancePriority = 0;
            _isMoving = false;
            IsAttacking = false;
        }

        public bool ShouldAttack(float distance)
        {
            float enterDist = _scale * AttackEnterRange;
            float exitDist = _scale * AttackExitRange;

            if (IsAttacking)
            {
                return distance <= exitDist;
            }
            return distance <= enterDist;
        }

        public void MoveToward(Vector3 targetPos)
        {
            if (!_isMoving)
            {
                _isMoving = true;
                IsAttacking = false;
                _agent.avoidancePriority = 50;
                _agent.speed = _speed;
                _lastSetDest = _transform.position;
            }

            if (Vector3.Distance(_lastSetDest, targetPos) > RetargetThreshold)
            {
                _agent.SetDestination(targetPos);
                _lastSetDest = targetPos;
            }

            FaceTarget(targetPos);
        }

        public void StandAndFace(Vector3 targetPos)
        {
            if (_isMoving)
            {
                _isMoving = false;
                _agent.ResetPath();
                _agent.velocity = Vector3.zero;
                _agent.speed = 0f;
                _agent.avoidancePriority = 0;
            }
            IsAttacking = true;
            FaceTarget(targetPos);
        }

        public void Stop()
        {
            if (_isMoving)
            {
                _isMoving = false;
                _agent.ResetPath();
                _agent.velocity = Vector3.zero;
                _agent.speed = 0f;
                _agent.avoidancePriority = 0;
            }
            IsAttacking = false;
        }

        public void Warp(Vector3 position)
        {
            _agent.Warp(position);
            _isMoving = false;
            _lastSetDest = position;
        }

        private void FaceTarget(Vector3 targetPosition)
        {
            Vector3 dir = targetPosition - _transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                _transform.rotation = Quaternion.LookRotation(dir);
            }
        }
    }
}
