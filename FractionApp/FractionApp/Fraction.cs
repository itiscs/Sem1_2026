using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.Remoting;
using System.Security.Cryptography;
using System.Text;

namespace FractionApp
{
    public class Fraction:IComparable  // класс
    {
        // поля
        private int chis;
        private int znam;


        //свойства
        public int Chis
        {
            get  
            { 
                return chis;
            }
            set 
            { 
                chis = value;
                Sokr();
            }
        }
        public int Znam
        {
            get
            {
                return znam;
            }
            set
            {
                if (value == 0)
                    throw new DivideByZeroException("знаменатель не может быть 0");
                znam = value;
                Sokr();
            }
        }
        //конструктор

        public Fraction(int c, int z)
        {
            Znam = z;
            Chis = c;
        }

        public Fraction() : this(0,1)
        {
        }
        //public Fraction()
        //{
        //    znam = 1;
        //}
        public Fraction(int c) : this(c, 1)
        {
        }
        //public Fraction(int c)
        //{
        //    Chis = c;
        //    Znam = 1;
        //}


        // методы

        private void Sokr()
        {
            if (chis * znam == 0)
                return;
            if(znam < 0)
            {
                chis = -chis;
                znam = -znam;
            }
            int a = Math.Abs(chis);
            int b = Math.Abs(znam);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            chis /= a;
            znam /= a;
        }

        public void ShowFrac()
        {
            Console.WriteLine($"{chis}/{znam}");
        }

        public void SetChisl(int c)
        {
            chis = c;
        }
       
        public void SetZnam(int z)
        {
            if (z == 0)
                throw new DivideByZeroException("знаменатель не может быть 0");
            znam = z;
        }
        public int GetChisl()
        {
            return chis;
        }
        public int GetZnam()
        {
            return znam;
        }

        // операторы

        public void Mult(Fraction f)
        {
            this.Chis = this.Chis * f.Chis;
            this.Znam = this.Znam * f.Znam;
        }
        public static Fraction Mult(Fraction f1, Fraction f2)
        {
            return new Fraction(f1.Chis * f2.Chis, f1.Znam * f2.Znam);
        }
        public static Fraction operator*(Fraction f1, Fraction f2)
        {
            return new Fraction(f1.Chis * f2.Chis, f1.Znam * f2.Znam);
        }
        public static Fraction operator /(Fraction f1, Fraction f2)
        {
            return new Fraction(f1.Chis * f2.Znam, f1.Chis * f2.Znam);
        }
        public static Fraction operator +(Fraction f1, Fraction f2)
        {
            return new Fraction(f1.Chis * f2.Znam + f1.Znam*f2.Chis, 
                 f1.Znam * f2.Znam);
        }
        public static Fraction operator -(Fraction f1, Fraction f2)
        {
            return new Fraction(f1.Chis * f2.Znam - f1.Znam * f2.Chis,
                 f1.Znam * f2.Znam);
        }
        public static Fraction operator ++(Fraction f)
        {
            return new Fraction(f.Chis + f.Znam, f.Znam);
        }

        public static bool operator>(Fraction f1, Fraction f2)
        {
            return f1.Chis*f2.Znam > f2.Chis*f1.Znam;
        }
        public static bool operator<(Fraction f1, Fraction f2)
        {
            return f1.Chis * f2.Znam < f2.Chis * f1.Znam;
        }
        public static bool operator >=(Fraction f1, Fraction f2)
        {
            return f1.Chis * f2.Znam >= f2.Chis * f1.Znam;
        }
        public static bool operator <=(Fraction f1, Fraction f2)
        {
            return f1.Chis * f2.Znam >= f2.Chis * f1.Znam;
        }

        public static bool operator==(Fraction f1, Fraction f2)
        {
            return f1.Chis == f2.Chis &&  f1.Znam == f2.Znam;
        }

        public static bool operator!=(Fraction f1, Fraction f2)
        {
            return ! (f1==f2);
        }

        public override bool Equals(object? obj)
        {
            if(obj is Fraction)
            {
                Fraction f = (Fraction)obj;
                return this == f;
            }
            return false;
        }


        public override string ToString()
        {
            if (Znam == 1)
                return $"{chis}";
            return $"{chis}/{znam}";
        }

        public int CompareTo(object? obj)
        { 
            Fraction f = obj as Fraction ?? throw new ArgumentException("неправильный тип");

            if (this < f)
                return -1;

            if (this == f)
                return 0;

            return -1;
        }
    }



}
