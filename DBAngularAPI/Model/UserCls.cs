namespace DBAngularAPI.Model
{
    public class UserCls
    {
        public int uid { set; get; }
        public string? name { set; get; }
        public int age {  set; get; }
        public string? addr{ set; get; }
        public string? email { set; get; }
        public string? photo { set; get; }

        public string? uname { set; get; }
        public string? password { set; get; }
    }
    public class UserCreateDTO
    {
        public string? name { set; get; }
        public int age { set; get; }
        public string? addr { set; get; }
        public string? email { set; get; }
        public IFormFile? path { set; get; }

        public string? uname { set; get; }
        public string? password { set; get; }
    }
    public class UserLoginDTO
    {
        public string? uname { set; get; }
        public string? password { set; get; }
    }
}
