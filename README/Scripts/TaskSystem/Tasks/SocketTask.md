Задача ждет, пока в указанный интерактор <font color="cyan">socket</color> не будет установлен [[XRGrabInteractable]]

Поля: 
- [[XRSocketInteractor]] <font color="cyan">socket</color>	
- [[DisablingType]] <font color="cyan">disablingType</color>:
	Если <font color="cyan">disablingType</color> == Enabled, то после вставки объекта:
		Объект ([[XRGrabInteractable]]) и его коллайдеры будут выключены, его [[Rigidbody]] будет сделан ==kinematic==.
		Сокет ([[XRSocketInteractor]]) и его коллайдер будут выключены
	Если <font color="cyan">disablingType</color> == Layers, то после вставки объекта:
		IntearctionLayers у объекта и сокеты будут переключены на "NotInteractable", с которым не могу взаимодействовать руки.
	Если <font color="cyan">disablingType</color> == None, то после вставки объекта он останется доступным к взаимодействию
Методы
- void <font color="cyan">EnableInteractable()</cyan>:
	Возвращает объекту, который был вставлен в сокет, возможность взаимодействия с руками