using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

//создание бесконечного моря с использованием секторов
public class WaterEndlessSquare : MonoBehaviour
{
    [SerializeField] Material seaMat;
    //параметры сектора моря
    private float squareWidth = 800f;
    private float innerSquareResolution = 5f;
    private float outerSquareResolution = 25f;
    //список со всеми меш секторами моря - океан что можно наблюдать
    List<WaterSquare> waterSquares = new List<WaterSquare>();
    //компоненты необходимые для потока
    //таймер, который отслеживает секунды начиная со Start() для обновления воды, нужен тк невозможно использовать Time.time в потоке
    public static float secondsSinceStart;
    //позиция моря должна обновляться в потоке тк оно следует за кораблем
    //не тоже самое что позиция корабля тк море двигается с таким же разрешением как и разрешение наименьшего сектора моря
    Vector3 oceanPos;
    //Has the thread finished updating the water so we can add the stuff from the thread to the main thread
    //закончил ли поток обновление моря, если да, то уже можно добавить компоненты из потока в главный поток
    bool hasThreadUpdatedWater;
    //***
    void Start()
    {
        Application.targetFrameRate = 60;
        // QualitySettings.shadows = ShadowQuality.HardOnly;
        // QualitySettings.shadowResolution = ShadowResolution.Low;
        // QualitySettings.shadowDistance = 0.001f;
        // QualitySettings.shadowNearPlaneOffset = 0;
        //создание моря
        CreateEndlessSea();
    }

    //инициализация моря созданием всех его 9 секторов
    void CreateEndlessSea()
    {
        float yPos = transform.position.y;
        //центральный сектор
        AddWaterPlane(0f, 0f, yPos, squareWidth, innerSquareResolution);
        //8 секторов что окружают главный
        for (int x = -1; x <= 1; x += 1)
        {
            for (int z = -1; z <= 1; z += 1)
            {
                //пропуск координат центрального сектора
                if (x == 0 && z == 0)
                {
                    continue;
                }
                AddWaterPlane(x * squareWidth, z * squareWidth, yPos, squareWidth, innerSquareResolution);
            }
        }
    }

    //добавление плоскости моря
    void AddWaterPlane(float xCoord, float zCoord, float yPos, float squareWidth, float spacing)
    {
        GameObject waterPlane = new GameObject();
        waterPlane.AddComponent<MeshFilter>();
        waterPlane.AddComponent<MeshRenderer>().material = seaMat;
        //включение плоскости
        waterPlane.SetActive(true);
        //смена позиции
        Vector3 centerPos = transform.position;

        centerPos.x += xCoord;
        centerPos.y = yPos;
        centerPos.z += zCoord;

        waterPlane.transform.position = centerPos;
        //добавление родителя
        waterPlane.transform.parent = transform;
        //задание плоскости моря свойств движущейся воды, ее ширины и разрешения, чтобы сгенерировать меш моря
        WaterSquare newWaterSquare = new WaterSquare(waterPlane, squareWidth, spacing);

        waterSquares.Add(newWaterSquare);
    }
}