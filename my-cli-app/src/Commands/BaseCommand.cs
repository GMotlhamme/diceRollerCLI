using System;

namespace MyCliApp.Commands
{
    public abstract class BaseCommand
    {
        public string CommandName { get; set; }
        public string CommandDescription { get; set; }

        public abstract void Execute(string[] args);
    }
}