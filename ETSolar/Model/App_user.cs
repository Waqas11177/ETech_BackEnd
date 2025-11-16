namespace ETSolar.Model
{
    public class App_user
    {

            public int? USer_id { get; set; }
            public string User_name { get; set; }
            public string User_email { get; set; }
            public string User_password { get; set; }
            public int? IsActive { get; set; }
            public DateOnly? CreatedOn { get; set; }
        
    }
}
