namespace Lab2_Task1
{
    public class Record : RecordBase
    {
        public Record(string fullName, string homePhone, string workPhone, string mobilePhone, DateTime birthday)
        {
            FullName = fullName;
            HomePhone = homePhone;
            WorkPhone = workPhone;
            MobilePhone = mobilePhone;
            Birthday = birthday;
        }
    }
}