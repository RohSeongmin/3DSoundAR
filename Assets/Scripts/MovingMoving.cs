using UnityEngine;

public class MovingMoving : MonoBehaviour
{
    public Rigidbody rb;
    public GameObject Inst;
    public float moveAmount = 1f;

    public void OnClicked(string dire) 
    {
        Debug.Log(dire);
        if (Inst == null) return;

        Vector3 dir = Vector3.zero;

        switch (dire)
        {
            case "Up": dir = Vector3.up; break;
            case "Down": dir = Vector3.down; break;
            case "Left": dir = Vector3.left; break;
            case "Right": dir = Vector3.right; break;
            case "Front": dir = Vector3.forward; break;
            case "Back": dir = Vector3.back; break;
        }

        rb.MovePosition(rb.position + dir * moveAmount);
    }
    public void Up()
    {
        OnClicked("Up");
    }
    public void Down()
    {
        OnClicked("Down");
    }
    public void Right()
    {
        OnClicked("Right");
    }
    public void Left()
    {
        OnClicked("Left");
    }
    public void Front()
    {
        OnClicked("Front");
    }
    public void Back()
    {
        OnClicked("Back");
    }
}
