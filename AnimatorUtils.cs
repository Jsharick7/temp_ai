using UnityEngine;

public class AnimatorUtils
{
    //for anything..
    public static int debugCount =0;

    public static void SetSingleBool(Animator animator, string boolToSet)
    {
        var parameters = animator.parameters;

        foreach (var param in parameters)
        {
            if (param.type == AnimatorControllerParameterType.Bool && param.name != boolToSet)
            {
                animator.SetBool(param.name, false);
            }
        }

        animator.SetBool(boolToSet, true);
    }

    public static void ClearAllBools(Animator animator)
    {
        var parameters = animator.parameters;
        foreach (var param in parameters)
        {
            if (param.type == AnimatorControllerParameterType.Bool)
            {
                animator.SetBool(param.name, false);
            }
        }
    }


    public static void SetAnimationSpeedByDistance(Animator animator, float distance, float baseDistance = 8f, float minSpeed = 0.8f, float maxSpeed = 1.3f)
    {
        // Calculate the speed ratio based on distance
        float speedRatio = distance / baseDistance;

        // Clamp the speed between minSpeed and maxSpeed
        float newSpeed = Mathf.Clamp(speedRatio, minSpeed, maxSpeed);

        // Apply the speed to the animator
        animator.speed = newSpeed;
    }

    public static void SetAnimationSpeedToDefault(Animator anim)
    {
        anim.speed = 1;
    }
}
