Используется, когда не нужно никаких действий от игрока, но нужно просто показать и озвучить ему какой то текст.
В <font color="cyan">Execute</color> делает <font color="cyan">await UniTask.WaitForSeconds(</color>===AudioDescription.Length===<font color="cyan"> + _afterAudioDelay);</color>
==AudioDescription.Length== - это длина аудиоподзказки из Data.AudioDescription
Поля:
- float <font color="cyan">afterAudioDelay</color> дополнительная задержка после проигрывания звука
