using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;

namespace Generator.Tasks.Block3
{
    internal class Type6
    {
        [TaskId("3.6.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X", "X", "X", "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.6.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X", "X", "X", "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.6.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X", "X", "X", "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.6.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X", "X", "X", "X" };
                td.Answer = new[] { "X" };
            }
        }

    }
}
