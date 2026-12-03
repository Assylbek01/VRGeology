Хранит список подзадач и работает в двух режимах - “WaitForAll” и “WaitForAny”.

В первом случае - ждет, пока все подзадачи будут выполнены, во втором - пока одна любая из подзадач выполнится.

Поля:
- <font color="cyan">_subTasks</color> (List<[[MonoBehaviourTask]]>) список подзадач.
- <font color="cyan">_executeTasksMode</color> (ExecuteTasksMode) - enum, может быть двух значений
	WaitForAll:
		Будет ждать, пока все подзадачи не будут выполнены
	WaitForAny
		Будет ждать, пока одна любая из подзадач не будет выполнена