using System;

public class SmartHomeFacade
{
    private readonly LightSystem _lights;
    private readonly AirConditioner _ac;
    private readonly Blinds _blinds;
    private readonly SecuritySystem _security;
    private readonly CoffeeMaker _coffeeMaker;
    private readonly MusicSystem _music;

    private readonly DiscoBall _discoBall;
    private readonly NeonLights _neonLights;

    public SmartHomeFacade()
    {
        _lights = new LightSystem();
        _ac = new AirConditioner();
        _blinds = new Blinds();
        _security = new SecuritySystem();
        _coffeeMaker = new CoffeeMaker();
        _music = new MusicSystem();

        // Бонус
        _discoBall = new DiscoBall();
        _neonLights = new NeonLights();
    }


    public void LeaveHome()
    {
        Console.WriteLine("\n--- Активація режиму 'Піти з дому' ---");
        _lights.TurnOff();
        _music.TurnOff();
        _ac.TurnOff();
        _blinds.Close();
        _coffeeMaker.TurnOff();
        _security.Arm();
        Console.WriteLine("Дім готовий до вашої відсутності.");
    }

    public void GoToSleep()
    {
        Console.WriteLine("\n--- Активація режиму 'Нічний режим' ---");
        _lights.SetBrightness(5);
        _music.TurnOff();
        _ac.SetTemperature(20);
        _blinds.Close();
        _security.Arm();
        Console.WriteLine("На добраніч!");
    }

    public void WakeUp()
    {
        Console.WriteLine("\n--- Активація режиму 'Прокинутися' ---");
        _security.Disarm();
        _blinds.Open();
        _lights.SetBrightness(70);
        _coffeeMaker.Brew();
        _music.PlayMusic("Ранковий плейлист");
        Console.WriteLine("Доброго ранку!");
    }


    public void StartPartyMode()
    {
        Console.WriteLine("\n--- Активація режиму 'Вечірка!' ---");
        _security.Disarm();
        _lights.SetBrightness(80);
        _ac.SetTemperature(22); 
        _blinds.Close();
        _music.PlayMusic("Плейлист для вечірки");

        _neonLights.SetPartyMode();
        _discoBall.TurnOn();
        Console.WriteLine("Вечірка починається!");
    }
}