namespace _02day2_Demo_Report
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("enter your choice  1. docx  2. json  3 .xml");
                int choice = Convert.ToInt32(Console.ReadLine());
                ReportFactory factory = new ReportFactory();
                Report report = factory.getSomeReport(choice);
                report.generateReport();

                Console.WriteLine("Do you wnat to continue? 'y/n'");
                string ynchoice = Console.ReadLine();
                if(ynchoice == "n")
                {
                    break;
                }

            }
        }
    }

    public abstract class Report
    {
        protected abstract void parse();
        protected abstract void validate();

        protected abstract void save();

        public virtual void generateReport()
        {
            parse();
            validate();
            save();
            Console.WriteLine("report generated");
        }

    }
    public abstract class SpecialReport : Report
    {
        protected abstract void reValidate();
        public override void generateReport()
        {
            parse();
            validate();
            reValidate();
            save();
            Console.WriteLine("special report generated");
        }

    }
    public class ReportFactory
    {
        public Report getSomeReport(int choice)
        {
            Report someReport = null;
            switch (choice)
            {
                case 1:
                    someReport = new Docx();
                    break;
                case 2:
                    someReport = new Json();
                    break;
                case 3:
                    someReport = new XML();
                    break;

                default:
                    someReport = null;
                    break;
            }
            return someReport;
        }
    }

    public class XML : SpecialReport
    {
        protected override void parse()
        {
            Console.WriteLine("XML Parsed");
        }

        protected override void validate()
        {
            Console.WriteLine("XML validated");
        }
        protected override void save()
        {
            Console.WriteLine("XML Saved");
        }
              protected override void reValidate()
        {
            Console.WriteLine("XML re-validated");
        }
    }

    public class Docx : Report
    {
        protected override void parse()
        {
          Console.WriteLine("Docx parsed");
        }

        protected override void save()
        {
            Console.WriteLine("Docx saved");
        }

        protected override void validate()
        {
            Console.WriteLine("Docx validated");
        }
    }

    public class Json: Report
    {
        protected override void parse()
        {
            Console.WriteLine("json parsed");
        }

        protected override void save()
        {
            Console.WriteLine("json saved");
        }

        protected override void validate()
        {
            Console.WriteLine("json validated");
        }
    }
}

