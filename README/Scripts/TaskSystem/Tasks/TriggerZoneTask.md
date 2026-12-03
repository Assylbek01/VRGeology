
Поля:
- <font color="cyan">_expectedColliders</color> (Collider[]) массив коллайдеров, на которых будет реагировать триггер.
- <font color="cyan">_triggerZoneTaskMode</color> (TriggerZoneTaskMode) режим работы триггера.
	Если режим == TriggerEnter:
		Задача выполнится, когда один из коллайдеров в <font color="cyan">_expectedColliders</color> войдет в триггер
	Если режим == TriggerExit:
		Задача выполнится, когда один из коллайдеров в <font color="cyan">_expectedColliders</color> выйдет из триггера
