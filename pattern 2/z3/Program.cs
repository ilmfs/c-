using System;
namespace z3
{
    public interface ICommand
    {
        void Execute();
    }
    public class GameCharacter
    {
        public void Jump()
        {
            Console.WriteLine("персонаж прыгает");
        }
        public void Attack()
        {
            Console.WriteLine("персонаж атакует");
        }
        public void Defend()
        {
            Console.WriteLine("персонаж защищается");
        }
    }
    public class JumpCommand : ICommand
    {
        private GameCharacter character;
        public JumpCommand(GameCharacter character)
        {
            this.character = character;
        }
        public void Execute()
        {
            character.Jump();
        }
    }
    public class AttackCommand : ICommand
    {
        private GameCharacter character;
        public AttackCommand(GameCharacter character)
        {
            this.character = character;
        }
        public void Execute()
        {
            character.Attack();
        }
    }
    public class DefendCommand : ICommand
    {
        private GameCharacter character;
        public DefendCommand(GameCharacter character)
        {
            this.character = character;
        }
        public void Execute()
        {
            character.Defend();
        }
    }
    public class GameController
    {
        private ICommand command;
        public void SetCommand(ICommand command)
        {
            this.command = command;
        }
        public void PressButton()
        {
            command.Execute();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            GameCharacter hero = new GameCharacter();
            GameController controller = new GameController();
            ICommand jump = new JumpCommand(hero);
            ICommand attack = new AttackCommand(hero);
            ICommand defend = new DefendCommand(hero);
            controller.SetCommand(jump);
            controller.PressButton();
            controller.SetCommand(attack);
            controller.PressButton();
            controller.SetCommand(defend);
            controller.PressButton();
        }
    }
}
