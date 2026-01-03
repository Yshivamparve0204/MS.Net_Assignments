using day6_BVS;
using day6_CustomAttributes;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;

namespace day6_EmpLib
{
    //[BVS(companyName = "TCS", developerName ="shivam parve")]
    //[Serializable]
    [Table(TableName = " Employee")]
    public class Emp
    {
        private int _id;
        private string _name;
        private string _address;


        [Column(ColumnName = "Eid", ColumnType = "int")]
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        [Column(ColumnName ="Ename",ColumnType ="varchar(50)")]
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

 
        [Column(ColumnName = "EAddress", ColumnType = "varchar(50)")]
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }
    }
}
