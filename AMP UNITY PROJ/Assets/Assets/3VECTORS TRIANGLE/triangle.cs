using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Triangle : MonoBehaviour
{

    public Transform pointA;
    public Transform pointB;
    public Transform pointC;

     private Mesh mesh;

    private void Start()
    {
        mesh = gameObject.GetComponent<MeshFilter>().mesh;
    }

    private void Update()
    {
        Vector3[] vertices = new Vector3[3];
        Vector2[] uv = new
        Vector2[3];

        int[] triangles = new int[3];

        vertices[0] = transform.InverseTransformPoint(pointA.position);
        vertices[1] = transform.InverseTransformPoint(pointB.position);
        vertices[2] = transform.InverseTransformPoint(pointC.position);

        triangles[0] = 0;
        triangles[1] = 1;
        triangles[2] = 2;

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
    }
}