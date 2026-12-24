using UnityEngine;

public abstract class InputReaderBase : MonoBehaviour
{
    public abstract void SetUpInput(Collider2D collider);
    public abstract InputData GetInputData(in CollisionData collisionData, in float deltaTime);
}
