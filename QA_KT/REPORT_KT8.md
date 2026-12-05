# Отчет по КТ8. Анализ результатов тестирования браузеров (CSS Flexbox)

**ФИО, группа:** Самойловский Андрей Андреевич, ИТ 9.24.3

## 1. Данные о прогонах
Источник: WPT (Web Platform Tests) — CSS Flexbox.
* **Chrome:** 161.0.8200.0 (дата прогона: 2026-12-04)
* **Firefox:** 164.0a1 (дата прогона: 2026-12-04)
* **Safari:** 257 preview (дата прогона: 2026-12-04)

## 2. Таблица результатов проверок

| Проверка и ссылка | Chrome | Firefox | Safari |
| :--- | :--- | :--- | :--- |
| [align-content-001.htm](https://wpt.fyi/results/css/css-flexbox/align-content-001.htm) | PASS | PASS | PASS |
| [align-content-002.htm](https://wpt.fyi/results/css/css-flexbox/align-content-002.htm) | PASS | PASS | PASS |
| [align-content-007.htm](https://wpt.fyi/results/css/css-flexbox/align-content-007.htm) | PASS | PASS | FAIL |
| [aspect-ratio-intrinsic-size-009.html](https://wpt.fyi/results/css/css-flexbox/aspect-ratio-intrinsic-size-009.html) | PASS | PASS | FAIL |
| [align-self-016.html](https://wpt.fyi/results/css/css-flexbox/align-self-016.html) | PASS | FAIL | FAIL |
| [aspect-ratio-nonreplaced-max-content-contribution-001.html](https://wpt.fyi/results/css/css-flexbox/aspect-ratio-nonreplaced-max-content-contribution-001.html) | PASS | FAIL | FAIL |

## 3. Разбор одного расхождения

**Выбранная проверка:** `align-content-007.htm`
* **Ссылка на исходник:** `https://github.com/web-platform-tests/wpt/blob/master/css/css-flexbox/align-content-007.htm`
* **Что проверяется:** Свойство `align-content` во флекс-контейнере с `flex-wrap: wrap`. Тест проверяет правильное распределение строк (flex lines) по вертикали (например, `space-between` или `flex-end`).
* **Ожидаемый результат:** Браузер должен корректно выравнивать строки согласно заданному значению `align-content`. В тесте ожидается, что все квадраты будут спозиционированы на определенных координатах.
* **Фактический результат:** Chrome и Firefox проходят тест (PASS), а Safari 257 preview падает (FAIL). Скорее всего, Safari неправильно рассчитывает отступы между строками при переносе.

## 4. Вывод и следующий шаг

**Что подтверждают результаты:** 
Современные движки (Chrome, Firefox) отлично справляются с базовыми сценариями Flexbox (тесты 001 и 002 прошли везде). Однако существуют специфичные краевые случаи (комбинация `align-content` с переносами, или расчеты `aspect-ratio`), где поведение Safari отличается.

**Чего пока нельзя установить:** 
По этим данным нельзя точно сказать, является ли это багом в самом браузере Safari, или же ошибка кроется в самом тесте (например, тест написан с учетом особенностей движка WebKit). Также мы не знаем, как это влияет на реальных пользователей (не сломается ли верстка на сайте).

**Предложение по повторной проверке:**
1. **Какую версию браузера использовать:** Скачать и установить **Safari Technology Preview** (последнюю версию), а также актуальную стабильную версию Chrome.
2. **Какой тест использовать:** Открыть файл `align-content-007.htm` локально в обоих браузерах.
3. **Что зафиксировать:** Сделать скриншоты в обоих браузерах. Если в Safari Technology Preview верстка визуально «ломается» (квадраты не на своих местах) — это подтвержденный баг рендеринга. Если же тест проходится визуально, но WPT выдает FAIL — значит, проблема в самом тесте (он некорректно оценивает пиксели).