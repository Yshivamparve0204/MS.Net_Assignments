namespace day6_CustomAttributes
{
	[AttributeUsage(AttributeTargets.Class)]
    public class TableAttribute: Attribute
    {
		private string _tableName;

		public string TableName
		{
			get { return _tableName ; }
			set { _tableName  = value; }
		}

	}
	[AttributeUsage(AttributeTargets.Property)]
	public class ColumnAttribute: Attribute
	{
		private string _columnName;
		private string _columnType;

		public string ColumnType
		{
			get { return _columnType; }
			set { _columnType = value; }
		}

		public string ColumnName
		{
			get { return _columnName; }
			set { _columnName = value; }
		}



	}
}
