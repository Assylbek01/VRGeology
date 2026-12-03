# -*- coding: utf-8 -*-
# Тексты модуля 1 «Подготовка к полевым работам» (ПО 7). Источник — сценарий заказчика.
# kind: header — заголовок шага на панели; voice — озвучивается; text — только текст на панели; plate — зелёная плашка
TEXTS = [
 ("M1 Title","header","Модуль 1. Подготовка к полевым работам","1-модуль. Далалық жұмыстарға дайындық","Module 1. Preparation for field work"),
 ("M1 S1 Header","header","Шаг 1. Инструктаж по технике безопасности","1-қадам. Қауіпсіздік техникасы бойынша нұсқама","Step 1. Safety briefing"),
 ("M1 S2 Header","header","Шаг 2. Выбор и проверка СИЗ","2-қадам. ЖҚҚ таңдау және тексеру","Step 2. Selecting and checking PPE"),
 ("M1 S3 Header","header","Шаг 3. Техническое задание и карты","3-қадам. Техникалық тапсырма және карталар","Step 3. Technical task and maps"),
 ("M1 S4 Header","header","Шаг 4. Подготовка снаряжения","4-қадам. Жабдықты дайындау","Step 4. Preparing equipment"),
 ("M1 S5 Header","header","Шаг 5. Проверка портативного анализатора","5-қадам. Портативті анализаторды тексеру","Step 5. Checking the portable analyzer"),
 ("M1 S6 Header","header","Шаг 6. Проверка GPS-навигатора","6-қадам. GPS-навигаторды тексеру","Step 6. Checking the GPS navigator"),
 ("M1 S7 Header","header","Шаг 7. Проверка радиосвязи","7-қадам. Радиобайланысты тексеру","Step 7. Radio check"),

 ("M1 S1 Hello","voice","Здравствуйте! Начинаем подготовку к полевым геологическим работам. Любой выход в поле начинается с техники безопасности.","Сәлеметсіз бе! Далалық геологиялық жұмыстарға дайындықты бастаймыз. Далаға кез келген шығу қауіпсіздік техникасынан басталады.","Hello! Let's begin the preparation for field geological work. Every field trip starts with safety procedures."),
 ("M1 S1 Go table","voice","Пройдите к столу.","Үстелге өтіңіз.","Proceed to the table."),
 ("M1 S1 Sign log","voice","Откройте и распишитесь в журнале инструктажа.","Нұсқама журналын ашып, қол қойыңыз.","Open and sign the safety briefing log."),

 ("M1 S2 Go rack","voice","Пройдите к стеллажу со средствами индивидуальной защиты.","Жеке қорғаныс құралдары бар сөреге жақындаңыз.","Approach the rack with personal protective equipment."),
 ("M1 S2 Vest boots","voice","Наденьте сигнальный жилет и спецобувь.","Сигналдық кеудеше мен арнайы аяқ киімді киіңіз.","Put on the high-visibility vest and safety boots."),
 ("M1 S2 Field bag","voice","Возьмите полевую сумку.","Дала сөмкесін алыңыз.","Take the field bag."),
 ("M1 S2 Helmet","voice","Затем возьмите каску.","Содан кейін касканы алыңыз.","Then take a hard hat."),
 ("M1 S2 Inspect helmet","voice","Внимательно осмотрите её каркас на отсутствие трещин и, если дефектов нет, наденьте на голову.","Оның қаңқасында жарықшақтардың жоқтығын мұқият тексеріңіз, ақаулар болмаса, басыңызға киіңіз.","Carefully inspect its shell for cracks, and if there are no defects, put it on your head."),
 ("M1 S2 Plate","plate","Каркас целый. Трещин нет. Годна к использованию.","Қаңқасы бүтін. Жарықшақтар жоқ. Пайдалануға жарамды.","Frame is intact. No cracks. Ready for use."),

 ("M1 S3 Take docs","voice","Возьмите техническое задание и карту маршрута.","Техникалық тапсырма мен маршрут картасын алыңыз.","Take the technical task and the route map."),
 ("M1 S3 Study docs","voice","Изучите точки отбора проб и уберите документы в полевую сумку.","Сынама алу нүктелерін зерттеп, құжаттарды далалық сөмкеге салыңыз.","Study the sampling points and put the documents in the field bag."),
 ("M1 S3 Plate","plate","ТЗ №45. Участок «Северный». Маршрутная съемка.","№45 ТТ. «Солтүстік» учаскесі. Маршруттық түсірілім.","Task #45. \"Severny\" area. Route survey."),

 ("M1 S4 Pack bag","voice","Соберите полевую сумку.","Дала сөмкесін жинаңыз.","Pack your field bag."),
 ("M1 S4 Hammer compass diary","voice","Аккуратно уложите геологический молоток, компас и полевой дневник так, чтобы они надежно зафиксировались и не болтались при ходьбе.","Геологиялық балғаны, компасты және дала күнделігін жүрген кезде шайқалмайтындай етіп ұқыпты орналастырыңыз.","Carefully stow the geological hammer, transit compass, and field diary so they are securely fixed and do not rattle or shift while walking."),
 ("M1 S4 Route kit","voice","Также возьмите со стола и положите в сумку измерительную рулетку, складную геологическую лупу, белые тканевые мешочки для образцов, перманентный маркер с этикетками и бирками для маркировки, а также фотоаппарат — они понадобятся на маршруте.","Сондай-ақ үстелден өлшеуіш рулетканы, жиналмалы геологиялық лупаны, үлгілерге арналған ақ мата қапшықтарды, таңбалауға арналған этикеткалары мен биркалары бар перманентті маркерді және фотоаппаратты алып, сөмкеге салыңыз — олар маршрутта қажет болады.","Also take the measuring tape, 10x folding geological loupe, white calico sample bags, permanent marker with labels and tags for sample marking, and camera from the table and place them in the bag — you will need them on the route."),

 ("M1 S5 Analyzer on","voice","Возьмите портативный анализатор пород и нажмите кнопку включения.","Портативті тау жыныстарының анализаторын алып, іске қосу түймесін басыңыз.","Take the portable rock analyzer and press the power button."),
 ("M1 S5 Calibration sample","voice","Затем возьмите калибровочный образец.","Содан кейін калибрлеу үлгісін алыңыз.","Then take the calibration sample."),
 ("M1 S5 Test scan","voice","Плотно приложите носик прибора к эталону и запустите тестовое сканирование, чтобы убедиться в исправности сенсора и точности измерений.","Өлшемдердің дәлдігіне көз жеткізу үшін аспаптың ұшын эталонға тығыз тақап, тестілік сканерлеуді іске қосыңыз.","Firmly press the nozzle of the device against the standard and start a test scan to ensure sensor functionality and measurement accuracy."),
 ("M1 S5 Check display","voice","Дождитесь звукового сигнала и проверьте результаты на дисплее.","Дыбыстық сигналды күтіп, нәтижелерді дисплейден тексеріңіз.","Wait for the beep and check the results on the display."),
 ("M1 S5 Plate","plate","Калибровка пройдена. Сенсор исправен.","Калибрлеу өтті. Сенсор жарамды.","Calibration passed. Sensor is functional."),

 ("M1 S6 GPS on","voice","Возьмите GPS-навигатор и включите его.","GPS-навигаторды алып, оны қосыңыз.","Take the GPS navigator and turn it on."),
 ("M1 S6 Satellites","voice","Дождитесь захвата спутников и проверьте уровень заряда батареи.","Серіктерді тапқанша күтіңіз және батареяның қуат деңгейін тексеріңіз.","Wait for satellite lock and check the battery level."),
 ("M1 S6 Plate","plate","Спутники найдены. Батарея 100%. Координаты зафиксированы.","Серіктер табылды. Батарея 100%. Координаттар бекітілді.","Satellites found. Battery 100%. Coordinates locked."),
 ("M1 S6 No navigation","voice","Без навигации выход на маршрут запрещен.","Навигациясыз маршрутқа шығуға тыйым салынады.","Going on a route without navigation is prohibited."),
 ("M1 S6 Belt","text","Закрепите навигатор на поясе.","Навигаторды белдікке бекітіңіз.","Attach the navigator to your belt."),

 ("M1 S7 Radio call","voice","Последний, но самый важный шаг — проверка связи. Включите рацию, настройтесь на рабочий канал и вызовите базу.","Соңғы, бірақ ең маңызды қадам — байланысты тексеру. Рацияны қосып, жұмыс арнасына баптаңыз және базаны шақырыңыз.","The final, yet most important step is checking communications. Turn on the radio, tune to the working channel, and call the base."),
 ("M1 S7 Base reply","voice","База на связи, слышу вас хорошо.","База байланыста, сізді жақсы естіп тұрмын.","Base is online, reading you loud and clear."),
 ("M1 S7 Plate","plate","Сигнал стабильный. Связь с базой подтверждена.","Сигнал тұрақты. Базамен байланыс расталды.","Signal is stable. Base connection confirmed."),
 ("M1 S7 Chest mount","text","Повесьте рацию на крепление жилета.","Рацияны кеудешенің бекіткішіне іліңіз.","Attach the radio to the vest mount."),

 ("M1 Final","voice","Подготовка полностью завершена. Все средства индивидуальной защиты надеты, снаряжение укомплектовано, приборы и радиосвязь проверены. Вы готовы к выходу на маршрут.","Дайындық толығымен аяқталды. Барлық жеке қорғаныс құралдары киілді, жабдықтар жиналды, аспаптар мен радиобайланыс тексерілді. Сіз маршрутқа шығуға дайынсыз.","Preparation is fully complete. All personal protective equipment is on, gear is packed, and instruments and radio communications have been checked. You are ready to start the route."),
]
