using UnityEngine;
using System.Collections.Generic;

public class SelectionManager : MonoBehaviour
{
    List<Unit> selectedUnits;
    Vector2 startPosition;
    Vector2 endPosition;
    LineRenderer lineRenderer;
    Vector2 targetPosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectedUnits = new List<Unit>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // При нажатии берётся начальная позиция мыши
        {
            startPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, startPosition);
            lineRenderer.SetPosition(1, startPosition);
            lineRenderer.SetPosition(2, startPosition);
            lineRenderer.SetPosition(3, startPosition);
            lineRenderer.SetPosition(4, startPosition);
        }

        if (Input.GetMouseButton(0))
        {
            Vector2 currentPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            lineRenderer.SetPosition(0, startPosition);
            lineRenderer.SetPosition(1, new Vector2(currentPosition.x, startPosition.y));
            lineRenderer.SetPosition(2, new Vector2(currentPosition.x, currentPosition.y));
            lineRenderer.SetPosition(3, new Vector2(startPosition.x, currentPosition.y));
            lineRenderer.SetPosition(4, new Vector2(startPosition.x, startPosition.y));
        }

        if (Input.GetMouseButtonUp(0)) // Создание прямоугольника выбора
        {
            endPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            for (int i = 0; i < selectedUnits.Count; i++) // Очистка массива
            {
                selectedUnits[i].Diselect();
            }

            selectedUnits.Clear();
            Collider2D[] colliders = Physics2D.OverlapAreaAll(startPosition, endPosition);

            for (int i = 0; i < colliders.Length; i++)
            {
                Unit unit = colliders[i].GetComponent<Unit>();
                if (unit != null)
                {
                    if(unit.myRegiment != null)
                    {
                        foreach(Unit regimentUnit in unit.myRegiment.units)
                        {
                            if (!selectedUnits.Contains(regimentUnit))
                            {
                                regimentUnit.Select();
                                selectedUnits.Add(regimentUnit);
                            }
                        }
                    }
                    else
                    {
                        unit.Select();
                        selectedUnits.Add(unit); // Засовываем в массив юнита
                    }

                }

            }

            lineRenderer.enabled = false;
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            if (selectedUnits.Count > 1)
            {
                GameObject newRegimentObj = new GameObject("Regiment_Group");
                Regiment regiment = newRegimentObj.AddComponent<Regiment>();
                regiment.Initialize(selectedUnits);
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (selectedUnits.Count > 0)
            {
                Unit firstUnit = selectedUnits[0];
                if (firstUnit.myRegiment != null)
                {
                    targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    firstUnit.myRegiment.MoveToGroup(targetPosition);
                }
                else
                {

                    Vector2 groupCenter = Vector2.zero;

                    for (int i = 0; i < selectedUnits.Count; i++)
                    {
                        Unit unit = selectedUnits[i];
                        groupCenter += (Vector2)unit.transform.position;
                    }

                    groupCenter /= selectedUnits.Count;

                    targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

                    for (int i = 0; i < selectedUnits.Count; i++)
                    {
                        Unit unit = selectedUnits[i];
                        Vector2 offset = (Vector2)unit.transform.position - groupCenter;
                        Vector2 individualTarget = targetPosition + offset;
                        unit.MoveTo(individualTarget);
                    }
                }
            }
        }
    }
}
