using System;
using System.Linq;
using UnityEngine;

public class WhiteboardMarker : MonoBehaviour
{
    [SerializeField] private Transform _tip;
    [SerializeField] private int _penWidth = 5;
    [SerializeField] private float _raycastLength;
    [SerializeField] private LayerMask layer;
    [SerializeField] private Color _color;
    
    private Color[] _colors;

    private RaycastHit _touch;
    private Whiteboard _whiteboard;
    private Vector2 _touchPos, _lastTouchPos;
    private Quaternion _lastTouchRot;
    private bool _touchedLastFrame;

    public event Action TouchedWhiteboard;

    private void Start()
    {
        _colors = Enumerable.Repeat(_color, _penWidth * _penWidth).ToArray();
    }

    private void Update() => Draw();

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(_tip.position, _tip.position + (_tip.forward * _raycastLength));
    }

    public void Draw()
    {
        if (Physics.Raycast(_tip.position, _tip.forward, out _touch, _raycastLength, layer))
        {
            if (_whiteboard || _touch.transform.TryGetComponent(out _whiteboard))
            {
                _touchPos = new Vector2(_touch.textureCoord.x, _touch.textureCoord.y);

                var x = (int)(_touchPos.x * _whiteboard.textureSize.x - (_penWidth / 2));
                var y = (int)(_touchPos.y * _whiteboard.textureSize.y - (_penWidth / 2));

                if (y < 0 || y > _whiteboard.textureSize.y || x < 0 || x > _whiteboard.textureSize.x) return;

                if (_touchedLastFrame)
                {
                    _whiteboard.texture.SetPixels(x, y, _penWidth, _penWidth, _colors);

                    for(float f = 0.01f; f < 1.00f; f += 0.01f)
                    {
                        var lerpX = (int)Mathf.Lerp(_lastTouchPos.x, x, f);
                        var lerpY = (int)Mathf.Lerp(_lastTouchPos.y, y, f);
                        _whiteboard.texture.SetPixels(lerpX, lerpY, _penWidth, _penWidth, _colors);
                    }

                    transform.rotation = _lastTouchRot;

                    _whiteboard.texture.Apply();

                    TouchedWhiteboard?.Invoke();
                }

                _lastTouchPos = new Vector2(x, y);
                _lastTouchRot = transform.rotation;
                _touchedLastFrame = true;
                return;
            }
        }

        _whiteboard = null;
        _touchedLastFrame = false;
    }
}
