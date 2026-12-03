 Базовый абстрактный класс для реализации задач. Хранит данные ([[TaskData]]) и список активируемых объектов ([[ActivatableMonoBehaviour]])
 
Поля:
- <font color="cyan">Data</color> ([[TaskData]]): Данные, которые нужно донести до игрока во время выполнения задачи. По умолчанию это заголовок, описание и аудио версия описания.
- <font color="cyan">_activatables</color> (<font color="cyan">List</color><[[ActivatableMonoBehaviour]]>) в начале задачи у каждого из этих объектов он вызовет методы <font color="cyan">Activate()</color> а по завершению задачи вызовет <font color="cyan">Deactivate()</color>
Методы:
- <font color="cyan">BeforeStart()</color>: Вызывает <font color="cyan">Activate()</color> у всех [[ActivatableMonoBehaviour]] в списке <font color="cyan">_activatables</color>.  
- <font color="cyan">Execute()</color>: При выполнении [[TaskSystem]] ждет завершения этого асинхронного метода. Его завершение считается выполнением задачи
- <font color="cyan">CompleteTask()</color>: Вызывает <font color="cyan">Deactivate()</color> у всех [[ActivatableMonoBehaviour]] в списке <font color="cyan">_activatables</color>.  
 