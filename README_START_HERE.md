# Контролно упражнение — GitHub + NUnit + Moq

Проектът е готов за Visual Studio 2022 и .NET 8. Всички нужни NuGet пакети
са декларирани в `CheckoutControl.Tests.csproj`.

1. Отворете `CheckoutControl.sln`.
2. Изчакайте Restore на NuGet пакетите; при необходимост: Solution → Restore NuGet Packages.
3. Пуснете **Test → Test Explorer → Run All**. В началото има един примерен тест.
4. Създайте свое хранилище в GitHub, направете начален commit в `main`,
   създайте branch `feature/checkout-tests` и работете в него.
5. Решете задачите от печатния работен лист. Не променяйте интерфейса.
6. Направете два смислени commit-а в работния branch и го публикувайте.
7. Отворете Pull Request към `main`, но НЕ го сливайте преди проверка.
8. Попълнете `PREDAVANE.txt` с линковете и броя успешни тестове.

### Важни условия
- `IsFreeDelivery(100m)` трябва да връща `true`.
- Отрицателна сума хвърля `ArgumentOutOfRangeException`.
- `CalculateFinalPrice(80m, "SAVE10")` връща 70m, ако доставчикът
  на отстъпки върне 10m. Конфигурирайте зависимостта с Moq.
- За празен промокод се връща сумата без извикване на `GetDiscount`.
- Не предавайте `bin`, `obj` и `.vs`. Не включвайте пароли или токени.

Ако GitHub е недостъпен, направете Git историята локално и уведомете учителя.
