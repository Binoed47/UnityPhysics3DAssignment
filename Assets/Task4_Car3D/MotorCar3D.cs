using UnityEngine;
using UnityEngine.InputSystem;

public class MotorCar3D : MonoBehaviour
{
    public HingeJoint[] motorWheels;
    public float maxMotorVelocity = 500f;
    public float motorForce = 150f;
    public bool freeSpinWhenIdle = true;

    float input;

    void Awake()
    {
        if (motorWheels == null || motorWheels.Length == 0)
            motorWheels = GetComponentsInChildren<HingeJoint>();
    }

    void Update()
    {
        input = 0f;
        if (Keyboard.current == null) return;

        if (Keyboard.current.dKey.isPressed) input += 1f;
        if (Keyboard.current.aKey.isPressed) input -= 1f;
    }

    void FixedUpdate()
    {
        if (motorWheels == null) return;

        bool active = Mathf.Abs(input) > 0.01f;

        foreach (var joint in motorWheels)
        {
            if (joint == null) continue;

            JointMotor motor = joint.motor;
            motor.targetVelocity = input * maxMotorVelocity;
            motor.force = active ? motorForce : 0f;
            motor.freeSpin = !active && freeSpinWhenIdle;

            joint.motor = motor;
            joint.useMotor = active;
        }
    }
}
