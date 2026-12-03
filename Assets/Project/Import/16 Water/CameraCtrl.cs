using UnityEngine;
using System.Collections;

public class CameraCtrl : MonoBehaviour
{
    public Transform objectToStick;
    public int zoomSpeed;
    public float rotateHorizSpeed;
    public float rotateVertSpeed;

    Transform camHolder;
    Camera thisCam;

    bool zoomInActive, zoomOutActive;
    bool turnLeftActive, turnRightActive;
    bool turnUpActive, turnDownActive;

    void Start()
    {
        zoomSpeed = 20;
        rotateHorizSpeed = 1;
        rotateVertSpeed = 0.5f;

        camHolder = new GameObject().transform;
        camHolder.name = "camHolder";

        thisCam = Camera.main;
        thisCam.transform.parent = camHolder.transform;
        thisCam.transform.localPosition = new Vector3(0, 0, 400);
        thisCam.transform.transform.localRotation = Quaternion.Euler(0, 180, 0);
        thisCam.transform.transform.localScale = Vector3.one;

        camHolder.rotation = Quaternion.Euler(350, 180, 0);
    }

    void Update()
    {
        Zoom();
        CheckRotateInput();
    }

    void CheckRotateInput()
    {
        //если клавиша нажата
        if (Input.anyKey)
        {
            HorizRotate();
            VertRotate();
        }
    }

    void HorizRotate()
    {
        Vector3 camHolderAngle = camHolder.localRotation.eulerAngles;
        //влево
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            camHolder.localRotation = Quaternion.Euler(camHolderAngle.x, camHolderAngle.y + rotateHorizSpeed, 0);
        }
        //вправо
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            camHolder.localRotation = Quaternion.Euler(camHolderAngle.x, camHolderAngle.y - rotateHorizSpeed, 0);
        }
        //управление мышью
        if (Input.GetMouseButton(0))
        {
            float mouseSpeed = 50;
            //влево
            if (Input.GetAxis("Mouse X") > 0)
            {
                camHolder.localRotation = Quaternion.Euler(camHolderAngle.x, camHolderAngle.y + rotateHorizSpeed * mouseSpeed * Time.deltaTime, 0);
            }
            //вправо
            else if (Input.GetAxis("Mouse X") < 0)
            {
                camHolder.localRotation = Quaternion.Euler(camHolderAngle.x, camHolderAngle.y - rotateHorizSpeed * mouseSpeed * Time.deltaTime, 0);
            }
        }

    }

    void VertRotate()
    {
        Vector3 camHolderAngle = camHolder.localRotation.eulerAngles;
        //выше
        if (Input.GetKey(KeyCode.UpArrow))
        {
            float targetAngle = camHolderAngle.x - rotateVertSpeed;
            if (targetAngle < 270)
            {
                targetAngle = 270;
            }

            camHolder.localRotation = Quaternion.Euler(targetAngle, camHolderAngle.y, 0);
        }
        //ниже
        if (Input.GetKey(KeyCode.DownArrow))
        {
            float targetAngle = camHolderAngle.x + rotateVertSpeed;
            if (targetAngle > 350)
            {
                targetAngle = 350;
            }
            camHolder.localRotation = Quaternion.Euler(targetAngle, camHolderAngle.y, 0);
        }

        if (Input.GetMouseButton(1))
        {
            float mouseSpeed = 100;

            //вверх
            if (Input.GetAxis("Mouse Y") < 0)
            {
                float targetAngle = camHolderAngle.x - rotateVertSpeed * mouseSpeed * Time.deltaTime;
                if (targetAngle < 270)
                {
                    targetAngle = 270;
                }
                camHolder.localRotation = Quaternion.Euler(targetAngle, camHolderAngle.y, 0);
            }
            //вниз
            if (Input.GetAxis("Mouse Y") > 0)
            {
                float targetAngle = camHolderAngle.x + rotateVertSpeed * mouseSpeed * Time.deltaTime;
                if (targetAngle > 350)
                {
                    targetAngle = 350;
                }
                camHolder.localRotation = Quaternion.Euler(targetAngle, camHolderAngle.y, 0);
            }
        }
    }

    void Zoom()
    {
        //если колесико мыши используется
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {
            Vector3 camPos = thisCam.transform.localPosition;
            float targetDistance = 0;
            //приближение
            if (Input.GetAxis("Mouse ScrollWheel") > 0)
            {
                targetDistance = camPos.z - zoomSpeed;
                if (targetDistance < 180)
                {
                    targetDistance = 180;
                }
            }
            else//отдаление
            {
                targetDistance = camPos.z + zoomSpeed;
                if (targetDistance > 500)
                {
                    targetDistance = 500;
                }
            }

            thisCam.transform.localPosition = new Vector3(camPos.x, camPos.y, targetDistance);
        }
        if (Input.anyKey)
        {
            Vector3 camPos1 = thisCam.transform.localPosition;
            float targetDistance1 = 0;
            if (Input.GetKey(KeyCode.LeftShift))
            {
                targetDistance1 = camPos1.z - zoomSpeed * 5 * Time.deltaTime;
                if (targetDistance1 < 180)
                {
                    targetDistance1 = 180;
                }
                thisCam.transform.localPosition = new Vector3(camPos1.x, camPos1.y, targetDistance1);
            }
            else if (Input.GetKey(KeyCode.LeftControl))//отдаление
            {
                targetDistance1 = camPos1.z + zoomSpeed * 5 * Time.deltaTime;
                if (targetDistance1 > 500)
                {
                    targetDistance1 = 500;
                }
                thisCam.transform.localPosition = new Vector3(camPos1.x, camPos1.y, targetDistance1);
            }

        }
    }

    public void ZoomInPressed()
    {
        zoomInActive = true;
    }
    public void ZoomInReleased()
    {
        zoomInActive = false;
    }
    public void ZoomOutPressed()
    {
        zoomOutActive = true;
    }
    public void ZoomOutReleased()
    {
        zoomOutActive = false;
    }
    //horiz
    public void RotateLeftPressed()
    {
        turnLeftActive = true;
    }
    public void RotateLeftReleased()
    {
        turnLeftActive = false;
    }
    public void RotateRightPressed()
    {
        turnRightActive = true;
    }
    public void RotateRightReleased()
    {
        turnRightActive = false;
    }
    //vert
    public void RotateUpPressed()
    {
        turnUpActive = true;
    }
    public void RotateUpReleased()
    {
        turnUpActive = false;
    }
    public void RotateDownPressed()
    {
        turnDownActive = true;
    }
    public void RotateDownReleased()
    {
        turnDownActive = false;
    }

    void ZoomSensorHandler()
    {
        if (zoomInActive)//отдаление
        {
            Vector3 camPos1 = thisCam.transform.localPosition;
            float targetDistance1 = 0;
            targetDistance1 = camPos1.z - zoomSpeed * 5 * Time.deltaTime;
            if (targetDistance1 < 180)
            {
                targetDistance1 = 180;
            }
            thisCam.transform.localPosition = new Vector3(camPos1.x, camPos1.y, targetDistance1);
        }
        else if (zoomOutActive)//отдаление
        {
            Vector3 camPos1 = thisCam.transform.localPosition;
            float targetDistance1 = 0;
            targetDistance1 = camPos1.z + zoomSpeed * 5 * Time.deltaTime;
            if (targetDistance1 > 500)
            {
                targetDistance1 = 500;
            }
            thisCam.transform.localPosition = new Vector3(camPos1.x, camPos1.y, targetDistance1);
        }
    }

    void RotateSensorHandler()
    {
        //выше
        if (turnUpActive)
        {
            Vector3 camHolderAngle = camHolder.localRotation.eulerAngles;
            float targetAngle = camHolderAngle.x - rotateVertSpeed;
            if (targetAngle < 270)
            {
                targetAngle = 270;
            }
            camHolder.localRotation = Quaternion.Euler(targetAngle, camHolderAngle.y, 0);
        }
        //ниже
        else if (turnDownActive)
        {
            Vector3 camHolderAngle = camHolder.localRotation.eulerAngles;
            float targetAngle = camHolderAngle.x + rotateVertSpeed;
            if (targetAngle > 350)
            {
                targetAngle = 350;
            }
            camHolder.localRotation = Quaternion.Euler(targetAngle, camHolderAngle.y, 0);
        }
        //влево
        else if (turnLeftActive)
        {
            Vector3 camHolderAngle = camHolder.localRotation.eulerAngles;
            camHolder.localRotation = Quaternion.Euler(camHolderAngle.x, camHolderAngle.y + rotateHorizSpeed, 0);
        }
        //вправо
        else if (turnRightActive)
        {
            Vector3 camHolderAngle = camHolder.localRotation.eulerAngles;
            camHolder.localRotation = Quaternion.Euler(camHolderAngle.x, camHolderAngle.y - rotateHorizSpeed, 0);
        }
    }
}
