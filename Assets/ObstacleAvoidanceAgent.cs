using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class ObstacleAvoidanceAgent : Agent
{
    private Rigidbody rBody;
    public Transform Target;
    public Transform[] Obstacles;

    public override void Initialize()
    {
        this.rBody = this.GetComponent<Rigidbody>();
    }

    public override void OnEpisodeBegin()
    {
        // Reiniciar el agente
        this.rBody.angularVelocity = Vector3.zero;
        this.rBody.linearVelocity = Vector3.zero;
        this.transform.localPosition = new Vector3(0, 1f, 0);
        this.transform.localRotation = Quaternion.identity;

        // Posicionar los obst�culos aleatoriamente
        foreach (Transform obstacle in Obstacles)
        {
            obstacle.localPosition = new Vector3(Random.Range(-13f, 30f), 1f, Random.Range(-9f, 30f));
        }

        // Posicionar el objetivo
        Target.localPosition = new Vector3(Random.Range(-9f, 9f), 1f, Random.Range(-9f, 9f));
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Observaci�n de la velocidad del agente (3 valores)
        sensor.AddObservation(this.rBody.linearVelocity.x);
        sensor.AddObservation(this.rBody.linearVelocity.z);

        // Observaci�n de la posici�n relativa del objetivo (3 valores)
        Vector3 targetPosition = Target.localPosition;
        Vector3 agentPosition = this.transform.localPosition;
        sensor.AddObservation(targetPosition.x - agentPosition.x);
        sensor.AddObservation(targetPosition.z - agentPosition.z);

        // Observaci�n de las posiciones relativas de los obst�culos (8 obst�culos * 2 valores = 16 valores)
        foreach (Transform obstacle in Obstacles)
        {
            sensor.AddObservation(obstacle.localPosition.x - agentPosition.x);
            sensor.AddObservation(obstacle.localPosition.z - agentPosition.z);
        }

        // Total de observaciones: 2 (velocidad) + 2 (objetivo) + 16 (obst�culos) = 20 valores
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // Movimiento del agente
        float moveForward = actions.ContinuousActions[0];
        float rotate = actions.ContinuousActions[1];
        float moveSpeed = 1f;
        float rotateSpeed = 20f;

        this.rBody.AddForce(this.transform.forward * moveForward * moveSpeed, ForceMode.VelocityChange);
        this.transform.Rotate(transform.up, rotate * rotateSpeed * Time.deltaTime);

        // Recompensas
        float distanceToTarget = Vector3.Distance(this.transform.localPosition, Target.localPosition);
        if (distanceToTarget < 1.0f)
        {
            SetReward(1.0f);
            EndEpisode();
        }

        // Castigo por chocar con un obst�culo
        foreach (Transform obstacle in Obstacles)
        {
            float distanceToObstacle = Vector3.Distance(this.transform.localPosition, obstacle.localPosition);
            if (distanceToObstacle < 1.0f)
            {
                SetReward(-1.0f);
                EndEpisode();
            }
        }

        // Recompensa negativa por cada paso de tiempo
        SetReward(-0.001f);
    }
}