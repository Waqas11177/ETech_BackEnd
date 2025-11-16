namespace ETSolar.Model
{
    public class App_User_rights
    {
        public int User_id { get; set; }
        public int Module_id { get; set; }
        public string CanInsert { get; set; }
        public string CanUpdate { get; set; }
        public string CanDelete { get; set; }
    }
}
