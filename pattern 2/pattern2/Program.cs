using System;
namespace z1
{
    public interface ITicket
    {
        void Book();
    }
    public class PlaneTicket : ITicket
    {
        public void Book()
        {
            Console.WriteLine("бронирование авиабилета выполнено");
        }
    }
    public class TrainTicket : ITicket
    {
        public void Book()
        {
            Console.WriteLine("бронирование ж/д билета выполнено");
        }
    }
    public class BusTicket : ITicket
    {
        public void Book()
        {
            Console.WriteLine("бронирование автобусного билета выполнено");
        }
    }
    public abstract class TicketFactory
    {
        public abstract ITicket CreateTicket();
    }
    public class PlaneFactory : TicketFactory
    {
        public override ITicket CreateTicket()
        {
            return new PlaneTicket();
        }
    }
    public class TrainFactory : TicketFactory
    {
        public override ITicket CreateTicket()
        {
            return new TrainTicket();
        }
    }
    public class BusFactory : TicketFactory
    {
        public override ITicket CreateTicket()
        {
            return new BusTicket();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TicketFactory factory;
            factory = new PlaneFactory();
            ITicket plane = factory.CreateTicket();
            plane.Book();
            factory = new TrainFactory();
            ITicket train = factory.CreateTicket();
            train.Book();
            factory = new BusFactory();
            ITicket bus = factory.CreateTicket();
            bus.Book();
        }
    }
}
