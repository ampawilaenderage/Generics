namespace Generics
{
    delegate R MeinDelegate<R, P>(P parameter);

    internal class Generics
    {
        static void Main(string[] args)
        {
            Demo<int> intDemo = new Demo<int>();
            intDemo.Methode(100);
            Demo<bool> boolDemo = new Demo<bool>();
            boolDemo.Methode(true);

            Basisklasse bk = new Basisklasse { Wert = 111 };
            Subklasse sk = new Subklasse { Wert = 222 };
            Subsubklasse ssk = new Subsubklasse { Wert = 333 };
            ConDemo<Basisklasse, object> cd = new ConDemo<Basisklasse, object>();
            cd.Methode<int>(bk);
            cd.Methode<double>(sk);
            cd.Methode<bool>(ssk);
        }
    }


    class Demo<T>
    {
        public T Eigenschaft { get; private set; }
        public void Methode(T parameter)
        {
            Eigenschaft = parameter;
            Console.WriteLine("Value is " + Eigenschaft);
        }
    }

    class Basisklasse
    {
        public int Wert { get; set; }
        public int Age { get; set; }
    }

    class Subklasse : Basisklasse
    {

    }
    class Subsubklasse : Subklasse { }

    class ConDemo<T, R> where T : Basisklasse where R : new()
    {
        // delegate R MeinDelegate<out R, in P>(P parameter);
        public R Methode<M>(T parameter, M optional = default) where M : struct
        {
            Console.WriteLine($"parameter.Wert = {parameter.Wert}");
            return new R();
        }
    }
}
