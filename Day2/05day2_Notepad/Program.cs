namespace _05day2_Notepad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SpellCheckerFactory factory = new SpellCheckerFactory();
            IspellChecker someChecker = factory.GetIspellChecker("hin");
            Notepad notepad = new Notepad(someChecker);
            notepad.Cut();
            notepad.SpellChecker();
            EnglishSpellChecker e = new EnglishSpellChecker();
            Notepad n = new Notepad(e);
            n.Cut();
            n.SpellChecker();
            SpanishSpellChecker s = new SpanishSpellChecker();
            Notepad n1 = new Notepad(s);
            n1.Cut();
            n1.paste();
            n1.SpellChecker();

        }
    }
    class Notepad
    {
        private IspellChecker _checker;
        
        public Notepad(IspellChecker checker)
        {
            SpellCheckerFactory factory = new SpellCheckerFactory();
            if(checker==null)
            {
                _checker = factory.GetIspellChecker("en");
            }
            else
            {
                _checker = checker;
            }
        }
        public void Cut()
        {
            Console.WriteLine("this is cut method");
        }
        public void copy()
        {
            Console.WriteLine("this is copy method");
        }
        public void paste()
        {
            Console.WriteLine("this is paste method");
        }
        public void SpellChecker()
        {
            _checker.DoSpellCheck();
        }
    }
    public interface IspellChecker
    {
        void DoSpellCheck();
    }
    public class SpellCheckerFactory
    {
        IspellChecker _someChecker = null;
        public IspellChecker GetIspellChecker(string lang)
        {
            switch(lang)
            {
                case "en":
                    _someChecker = new EnglishSpellChecker();
                    break;
                case "ge":
                    _someChecker = new GermanSpellChecker();
                    break;
                case "sp":
                    _someChecker = new SpanishSpellChecker();
                    break;
                case "hin":
                    _someChecker = new HindiSpellChecker();
                    break;
                default:
                    _someChecker = new EnglishSpellChecker();
                    break;
            }
            return _someChecker;
        }
    }

    public class EnglishSpellChecker:IspellChecker
    {
        public void DoSpellCheck()
        {
            Console.WriteLine("this is english spell checker");
        }

    }

    public class GermanSpellChecker : IspellChecker
    {
        public void DoSpellCheck()
        {
            Console.WriteLine("this is german spell checker");
        }
    }

    public class SpanishSpellChecker : IspellChecker
    {
        public void DoSpellCheck()
        {
            Console.WriteLine("this is spanish spell checker");
        }
    }

    public class HindiSpellChecker : IspellChecker
    {
        public void DoSpellCheck()
        {
            Console.WriteLine("this is hindi spell checker");
        }
    }
}
