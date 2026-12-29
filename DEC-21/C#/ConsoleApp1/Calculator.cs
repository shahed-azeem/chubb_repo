using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Calculator
    {
        public int add(int a,int b)
        {
            return a+b;
        }

        public int sub(int a,int b)
        {
            return a-b;
        }

        public int mul(int a,int b)
        {
            return a*b;
        }

        public decimal div(int a,int b)
        {
            return a/b;
        }
    }
}