namespace TrainWise.Models
{
    public class User
    {
        public long Id { get; set; }           
        public string Username { get; set; }  
        public string Email { get; set; }     
        public string Password_Hash { get; set; }  

        public DateTime Created_At { get; set; }  

        public User()
        { }
    }
}