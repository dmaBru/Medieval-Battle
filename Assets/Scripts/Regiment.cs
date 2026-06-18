using UnityEngine;
using System.Collections.Generic;

public class Regiment : MonoBehaviour
{
    public List<Unit> units = new List<Unit>();
    public float spacing = 1f;
    public float regimentMaxSpeed;
    public Vector2 groupTarget;
    Vector2 groupCenter = Vector2.zero;
    float slowingRadius = 2f;
    public float regimentCurrentSpeed = 0f;

    public void Initialize(List<Unit> unitsToGroup)
    {
        units = new List<Unit>(unitsToGroup);

        regimentMaxSpeed = units[0].maxSpeed;

        foreach (Unit unit in units)
        {
            if (unit.maxSpeed < regimentMaxSpeed) regimentMaxSpeed = unit.maxSpeed;
            unit.myRegiment = this;
        }
    }

    public void MoveToGroup(Vector2 targetPosition)
    {
        if(units.Count == 0)
        {
            return;
        }

        float centerOffset = (units.Count - 1) / 2f;

        groupTarget = targetPosition;

        for(int i = 0; i < units.Count; i++)
        {
            float posX = (i - centerOffset) * spacing;
            Vector2 localSlotPos = new Vector2(posX, 0);
            Vector2 worldSlotPos = targetPosition + localSlotPos;
            units[i].MoveTo(worldSlotPos);

        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        groupCenter = Vector2.zero;
        for (int i = 0;i < units.Count;i++)
        {
            groupCenter += (Vector2)units[i].transform.position; ;
        }
        groupCenter /= units.Count;

        float distance = Vector2.Distance(groupCenter, groupTarget);

        if(distance < slowingRadius)
        {
            regimentCurrentSpeed = regimentMaxSpeed * (distance / slowingRadius);
        }
        else
        {
            regimentCurrentSpeed = regimentMaxSpeed;
        }
    }
}
