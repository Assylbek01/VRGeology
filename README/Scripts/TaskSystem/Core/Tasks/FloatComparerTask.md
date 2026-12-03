Ждет, пока не выполнится условие связанное с float числом. Условие зависит от <font color="cyan">_mode</color>
В <font color="cyan">BeforeStart</color> запоминается нынешнее значение <font color="cyan">Value</color> (в <font color="cyan">initialValue</color>), затем при необходимости дельта вычисляется по формуле <font color="cyan">Mathf.Abs(Value - initialValue)</color>

Поля:
- <font color="cyan">_mode</color> (FloatComparingMode) - enum, может быть трех значений:
	- WaitForEqualOrMore
		будет ждать, когда <font color="cyan">Value</color> станет больше или равно <font color="cyan">targetValue</color>, 
	- WaitForEqualOrLess
		будет ждать, когда <font color="cyan">Value</color>  станет меньше или равно <font color="cyan">targetValue</color>
	- WaitFOrDelta
		будет ждать, когда <font color="cyan">Mathf.Abs(Value - initialValue)</color>  станет больше или равно <font color="cyan">targetValue</color>. 

Чтобы использовать нужно от него унаследоваться и переопределить <font color="cyan">Value</color>
Например:
![[Pasted image 20250702161428.png]]
Эта таска будет сравнивать значение UI.Slider с указанным в <font color="cyan">targetValue</color>