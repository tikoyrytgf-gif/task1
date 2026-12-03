//Табличка 
///что хранит
/// value types(vt) - хранит само значение данных
///reference type(rt) - ссылка на данные в куче
///хранятся - в стеке или внутри объекта(vt), а rt - ссылка в куче
///byte - vt
/// sbyte - vt
/// short -vt
/// ushort - vt
/// int - vt
/// uint - vt
/// long - vt
/// ulong - vt
/// float - vt
/// double - vt
/// decimal - vt
/// bool - vt
/// char - vt
/// struct - vt
/// string - rt
/// ustring - rt
/// object - rt
/// int[] - rt
/// string[]  - rt
/// class - rt
//////////
int[] temps = { -5, 0, 12, 26, 18, -1, 31 };
foreach (int i in temps)
{
    if (i < 0)
    {
        Console.WriteLine($"Температура - {i},Холодно, наденьте пуховик");
    }
    else if (i >= 0 & i <= 15)
    {
        Console.WriteLine($"Температура - {i},Прохладно, нужна куртка");
    }
    else if (i >= 16 & i <= 25)
    {
        Console.WriteLine($"Температура - {i},Тепло, хватит кофты");
    }
    else
    {
        Console.WriteLine($"Температура - {i}, Жарко, берите футболку");
    }
}
////
for (int i = 0; i < 31; i++)
{
    if (i % 3 == 0)
    {
        Console.WriteLine("Fizz");
    }
    else if (i % 5 == 0)
    {
        Console.WriteLine("Buzz");
    }
    else if (i % 5 == 0 && i % 3 == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    else
    {
        Console.WriteLine($"{i}");
    }
}
////
string secret = "KRUTOKOD";
int k = 0;
do
{
    Console.WriteLine("Введите пароль");
    string password = Console.ReadLine();
    if (password == secret)
    {
        Console.WriteLine("Доступ разрешен");
        break;
    }
    else if (password != secret)
    {
        k++;
        if (k == 3)
        {
            Console.WriteLine("Аккаут отныне заблокан");
            break;
        }
        Console.WriteLine("Пароль не верный, Введите еще");
    }
}
while (k < 3);
////
int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };
int max = 0;
for (int z = 0; z < numbers.Length; z++)
{
    if (numbers[z] > max)
    {
        max = numbers[z];
    }
}
Console.WriteLine(max);
int sum = 0;
foreach (int smex in numbers)
{
    if (smex % 2 == 0)
    {
        sum = sum + smex;
    }
}
;
Console.WriteLine(sum);
int count = 0;
foreach (int cout in numbers)
{
    if (cout >= 10 && cout <= 25)
    {
        count++;
    }
}
;
Console.WriteLine(count);
////
int balance = 1000;
while (true)
{
    Console.WriteLine("Выберите действие");
    Console.WriteLine("1 - Показать баланс");
    Console.WriteLine("2 - Пополнить счет");
    Console.WriteLine("3 - Снять налик");
    Console.WriteLine("4 - Выход");
    string option = Console.ReadLine();
    switch (option)
    {
        case "1":
            Console.WriteLine($"Ваш баланс {balance}");
            break;
        case "2":
            Console.WriteLine("Введите сумму пополнения");
            int sumtobal = int.Parse(Console.ReadLine());
            if (sumtobal > 0)
            {
                balance = balance + sumtobal;
                Console.WriteLine($"Теперь ваш баланс - {balance}");
                break;
            }
            else
            {
                Console.WriteLine("Введите нормальное число");
                break;
            }
        case "3":
            Console.WriteLine("Введите сумму для снятия");
            int sumotbal = int.Parse(Console.ReadLine());
            if (sumotbal <= balance)
            {
                balance = balance - sumotbal;
                Console.WriteLine($"Теперь ваш баланс - {balance}");
                break;
            }
            else
            {
                Console.WriteLine("Ты бомж. У тебя бабок нет");
                break;
            }
        case "4":
            {
                return;
            }
    }

}