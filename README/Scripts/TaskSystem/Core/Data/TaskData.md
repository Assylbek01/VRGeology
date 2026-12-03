Данные, которые нужно донести до игрока во время выполнения задачи. По умолчанию это заголовок (<font color="cyan">Header</color>), описание (<font color="cyan">Description</color>) и аудио версия описания (<font color="cyan">AudioDescription</color>). 
Текста и звуки он берет из [[UnityEngine.Localization]]
### void <font color="cyan">SetAudio()</color>
Чаще всего аудио версия описания это озвученный текст из обычного описания, поэтому для удобства был написан метод . Он ищет строку в таблице звуков с таким же ключом как у <font color="cyan">Description</color>, если она существует. 
Вызывается в <font color="cyan">OnValidate</color> в [[MonoBehaviourTask]] и при нажатии кнопки <font color="cyan">"Set Audio"</color> в  [[TaskSystemEditor]]. 


![[Pasted image 20250703143235.png]]


Создание таблиц автоматизировано. [[UnityEngine.Localization]]