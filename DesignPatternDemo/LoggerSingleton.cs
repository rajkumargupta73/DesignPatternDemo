using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatternDemo
{
    public sealed class LoggerSingleton
    {
        private static LoggerSingleton _instance;
   
        private LoggerSingleton()
        {
           
        }
        public static LoggerSingleton Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new LoggerSingleton();
                }
                return _instance;
            }
        }
        public void Log(string message)
        {
            Console.WriteLine($"Log: {message}");
        }   
    }
}
