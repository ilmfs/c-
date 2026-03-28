using System;

namespace z5
{
    public abstract class ElectronicDevice
    {
        public abstract void TurnOn();
        public virtual void TurnOff()
        {
            Console.WriteLine("Device is turning off");
        }
    }
    public class TV : ElectronicDevice
    {
        public override void TurnOn()
        {
            Console.WriteLine("TV is turning on");
        }

        public override void TurnOff()
        {
            Console.WriteLine("TV is turning off");
        }
    }
    public class Radio : ElectronicDevice
    {
        public override void TurnOn()
        {
            Console.WriteLine("Radio is turning on");
        }
        public override void TurnOff()
        {
            Console.WriteLine("Radio is turning off");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ElectronicDevice tv = new TV();
            ElectronicDevice radio = new Radio();
            tv.TurnOn();
            tv.TurnOff();
            radio.TurnOn();
            radio.TurnOff();
        }
    }
}
