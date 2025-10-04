namespace Lab2_Task1
{
    public class RecordBase
    {
        public DateTime Birthday { get; set; }
        public string FullName { get; set; }
        public string HomePhone { get; set; }
        public string MobilePhone { get; set; }
        public string WorkPhone { get; set; }

        public string GetMobileOperator()
        {
            if (string.IsNullOrEmpty(MobilePhone))
                return "Невідомо";

            string mobile = MobilePhone.Replace("+", "").Replace(" ", "").Replace("-", "");
            if (mobile.Length < 3)
                return "Невідомо";

            string prefix = mobile.Substring(0, 3);

            return prefix switch
            {
                "067" or "068" => "Kyivstar",
                "050" or "066" or "095" or "096" or "097" or "099" => "Vodafone",
                "063" or "073" or "093" => "Lifecell",
                _ => "Невідомо"
            };
        }

        public override string ToString()
        {
            return $"ПІБ: {FullName}, Домашній: {HomePhone}, Робочий: {WorkPhone}, Мобільний: {MobilePhone}, День народження: {Birthday:dd.MM.yyyy}";
        }
    }
}