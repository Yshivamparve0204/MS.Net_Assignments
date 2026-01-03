namespace day6_BVS
{
	[AttributeUsage(AttributeTargets.Class)]
    public class BVS : Attribute

    {
		private string _companyName;
		private string _developerName;

		public string developerName
		{
			get { return _developerName; }
			set { _developerName = value; }
		}

		public string companyName
		{
			get { return _companyName; }
			set { _companyName = value; }
		}

	}
}
