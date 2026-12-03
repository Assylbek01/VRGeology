Управляет выполнением списка задач ([[MonoBehaviourTask]]), для каждой задачи сначала вызывает <font color="cyan">BeforeStart()</color>, дожидается <font color="cyan">async Execute()</color> и затем вызывает <font color="cyan">CompleteTask()</color>. Так же вызывает у глобального [[EventBus]] события начала и конца задачи

Поля:
- <font color="cyan">Tasks</color> (List\<MonoBehaviourTask\>) Список всех задач.
- <font color="cyan">StartTask</color> (int) - индекс задачи в списке, с который будет начинаться выполнение. Используется в эдиторе, если хочется пропустить какие то задачи для экономии времени
![[Pasted image 20250702154144.png]]

Имеет кастомный эдитор [[TaskSystemEditor]] 