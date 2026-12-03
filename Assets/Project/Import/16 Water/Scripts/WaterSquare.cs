using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//генерирует плоскость с определенным разрешением и изменяеет её для отображения волн
public class WaterSquare
{
    public Transform squareTransform;

    //добавление меша волн к полю MeshFilter
    public MeshFilter terrainMeshFilter;

    //размер в метрах
    private float size;
    //РАЗРЕШЕНИЕ - ширина одного сектора
    public float spacing;
    //количество вершин необходимое для генерации моря, основанное на "size" и "spacing"
    private int width;

    //для потока, чтобы обновлять море
    //локальные координаты текущего сектора для замены transformpoint при использовании в потоке
    public Vector3 centerPos;
    //последние вершины принадлежащие этому сектору
    public Vector3[] vertices;

    public WaterSquare(GameObject waterSquareObj, float size, float spacing)
    {
        this.squareTransform = waterSquareObj.transform;

        this.size = size;
        this.spacing = spacing;

        this.terrainMeshFilter = squareTransform.GetComponent<MeshFilter>(); 
        //расчеты для генерации меша моря
        width = (int)(size / spacing);
        //тк каждый сектор это 2 вершины, нужна 3-я
        width += 1;
        //центр моря
        float offset = -((width - 1) * spacing) / 2;

        Vector3 newPos = new Vector3(offset, squareTransform.position.y, offset);

        squareTransform.position += newPos;
        //запись координат текущего сектора
        this.centerPos = waterSquareObj.transform.localPosition;
        //генерация моря
        //начальное время, для измерения продолжительности генерации моря
        float startTime = System.Environment.TickCount;

        GenerateMesh();
        //расчет времени за которое море было сгенерировано, в секундах
        float timeToGenerateSea = (System.Environment.TickCount - startTime) / 1000f;

        //Debug.Log("сектор сгенерированн за " + timeToGenerateSea.ToString("0.0000") + " секунд");
        //запись вершин для обновления в потоке
        this.vertices = terrainMeshFilter.mesh.vertices;
    }

    //генерация меша моря
    public void GenerateMesh()
    {
        //вершины
        List<Vector3[]> verts = new List<Vector3[]>();
        //треугольники
        List<int> tris = new List<int>();
        //текстуризация
        //List<Vector2> uvs = new List<Vector2>();

        for (int z = 0; z < width; z++)
        {
            verts.Add(new Vector3[width]);

            for (int x = 0; x < width; x++)
            {
                Vector3 current_point = new Vector3();
                //получение координат вершины
                current_point.x = x * spacing;
                current_point.z = z * spacing;
                current_point.y = squareTransform.position.y;

                verts[z][x] = current_point;

                //uvs.Add(new Vector2(x,z));

                //не нужно генерировать первую координату треугольника каждый ряд
                //потому что она у всех одинакова
                if (x <= 0 || z <= 0)
                {
                    continue;
                }

                //каждый квадрат состоит из 2-х треугольников

                //юго-западная вершина треугольника
                tris.Add(x + z * width);
                tris.Add(x + (z - 1) * width);
                tris.Add((x - 1) + (z - 1) * width);
                //западо-южная вершина треугольника
                tris.Add(x + z * width);
                tris.Add((x - 1) + (z - 1) * width);
                tris.Add((x - 1) + z * width);
            }
        }

        //развертывание 2d массива вершин в 1d массив
        Vector3[] unfolded_verts = new Vector3[width * width];

        int i = 0;
        foreach (Vector3[] v in verts)
        {
            //копирывание всех элементов текущего 1d массива в определенный 1d массив
            v.CopyTo(unfolded_verts, i * width);

            i++;
        }
        //объявление меш объекта
        Mesh newMesh = new Mesh();
        newMesh.vertices = unfolded_verts;
        //newMesh.uv = uvs.ToArray();
        newMesh.triangles = tris.ToArray();
        //чтобы убедится что значение покачивания правильное
        newMesh.RecalculateBounds();
        //обновление нормалей отобразить изменение
        newMesh.RecalculateNormals();
        //добавление сгенерированного меша в к текущему объекту
        terrainMeshFilter.mesh.Clear();
        terrainMeshFilter.mesh = newMesh;
        terrainMeshFilter.mesh.name = "Water Mesh";

        //Debug.Log("количество вершин = " + terrainMeshFilter.mesh.vertices.Length);
    }
}