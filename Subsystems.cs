using System;

public class LightSystem
{
    public void TurnOn() => Console.WriteLine("Освітлення: увімкнено");
    public void TurnOff() => Console.WriteLine("Освітлення: вимкнено");
    public void SetBrightness(int level) => Console.WriteLine($"Освітлення: яскравість встановлено на {level}%");
}

public class AirConditioner
{
    public void TurnOn() => Console.WriteLine("Кондиціонер: увімкнено");
    public void TurnOff() => Console.WriteLine("Кондиціонер: вимкнено");
    public void SetTemperature(int temp) => Console.WriteLine($"Кондиціонер: температура {temp}°C");
}

public class Blinds
{
    public void Open() => Console.WriteLine("Жалюзі: відкрито");
    public void Close() => Console.WriteLine("Жалюзі: закрито");
}

public class SecuritySystem
{
    public void Arm() => Console.WriteLine("Охорона: увімкнено (режим 'Нікого немає вдома')");
    public void Disarm() => Console.WriteLine("Охорона: вимкнено");
}

public class CoffeeMaker
{
    public void Brew() => Console.WriteLine("Кавоварка: готую каву");
    public void TurnOff() => Console.WriteLine("Кавоварка: вимкнено");
}

public class MusicSystem
{
    public void TurnOn() => Console.WriteLine("Музика: увімкнено");
    public void TurnOff() => Console.WriteLine("Музика: вимкнено");
    public void PlayMusic(string playlist) => Console.WriteLine($"Музика: грає '{playlist}'");
}

public class DiscoBall
{
    public void TurnOn() => Console.WriteLine("Диско-куля: Обертається!");
    public void TurnOff() => Console.WriteLine("Диско-куля: вимкнено");
}

public class NeonLights
{
    public void SetPartyMode() => Console.WriteLine("Неонове підсвічування: режим вечірки активовано");
    public void TurnOff() => Console.WriteLine("Неонове підсвічування: вимкнено");
}