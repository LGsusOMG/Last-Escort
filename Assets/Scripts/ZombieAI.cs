using Pathfinding;
using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    private AIPath aiPath;

    void Start()
    {
        aiPath = GetComponent<AIPath>();
        if (aiPath != null)
        {
            aiPath.canMove = true;
            aiPath.canSearch = true;
            // AIPath does not define 'canRotate'; rotation is handled by other settings or components
        }
    }
}
