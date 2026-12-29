using System;
using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Rosgraph;
using RosMessageTypes.BuiltinInterfaces;

// One per scene. The only script that advances physics or publishes /clock.
[DefaultExecutionOrder(-100)]
public class Shared_SimClock : MonoBehaviour
{
    public static Shared_SimClock Instance { get; private set; }
    public double Now { get; private set; }

    public event Action<float> PreStep;   // apply forces here
    public event Action PostStep;         // read sensors and publish here
    public Func<bool> CanStep = () => true; // hook for ArduPilot SITL lockstep

    ROSConnection ros;


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        var go = new GameObject("Shared_SimClock");
        DontDestroyOnLoad(go);
        go.AddComponent<Shared_SimClock>();
    }

    void Awake()
    {
        Instance = this;
        Physics.simulationMode = SimulationMode.Script;
    }

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<ClockMsg>("/clock");
    }

    void FixedUpdate()
    {
        if (!CanStep()) return;

        float dt = Time.fixedDeltaTime;
        PreStep?.Invoke(dt);
        Physics.Simulate(dt);
        Now += dt;

        ros.Publish("/clock", new ClockMsg(Stamp()));
        PostStep?.Invoke();
    }

    public TimeMsg Stamp()
    {
        int sec = (int)Now;
        return new TimeMsg(sec, (uint)((Now - sec) * 1e9));
    }
}
